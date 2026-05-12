#include "globals.h"
#include <d3d11.h>
#include <objbase.h>
#include <imgui.h>
#include <imgui_impl_win32.h>
#include <imgui_impl_dx11.h>
#include <stdio.h>

#pragma comment(lib, "d3d11.lib")
#pragma comment(lib, "ole32.lib")

extern IMGUI_IMPL_API LRESULT ImGui_ImplWin32_WndProcHandler(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam);

// ============= Logger =============
static FILE* g_log = nullptr;
#define LOG(fmt, ...) do { fprintf(g_log, fmt "\n", ##__VA_ARGS__); fflush(g_log); } while(0)

// ============= Globals =============
static HHOOK           g_kbHook      = nullptr;
static HWND            g_overlayWnd  = nullptr;
static ID3D11Device*   g_d3dDevice   = nullptr;
static ID3D11DeviceContext* g_d3dCtx = nullptr;
static IDXGISwapChain* g_swapChain   = nullptr;
static ID3D11RenderTargetView* g_rtv = nullptr;
static volatile bool   g_running     = false;
static volatile bool   g_d3dReady    = false;
static volatile bool   g_imguiReady  = false;

// ============= Overlay Window =============
LRESULT CALLBACK OverlayWndProc(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam) {
    if (g_imguiReady && ImGui_ImplWin32_WndProcHandler(hWnd, msg, wParam, lParam))
        return 0;
    switch (msg) {
    case WM_DESTROY:
        PostQuitMessage(0); return 0;
    case WM_SIZE:
        if (g_swapChain && g_d3dCtx && wParam != SIZE_MINIMIZED) {
            UINT w = LOWORD(lParam), h = HIWORD(lParam);
            if (w > 0 && h > 0) {
                if (g_rtv) { g_rtv->Release(); g_rtv = nullptr; }
                g_swapChain->ResizeBuffers(0, w, h, DXGI_FORMAT_UNKNOWN, 0);
                ID3D11Texture2D* bb = nullptr;
                if (SUCCEEDED(g_swapChain->GetBuffer(0, __uuidof(ID3D11Texture2D), (void**)&bb)) && bb) {
                    g_d3dDevice->CreateRenderTargetView(bb, nullptr, &g_rtv);
                    bb->Release();
                }
            }
        }
        return 0;
    }
    return DefWindowProcW(hWnd, msg, wParam, lParam);
}

HWND CreateOverlayWindow(HINSTANCE hInst) {
    WNDCLASSEXW wc = { sizeof(wc) };
    wc.lpfnWndProc   = OverlayWndProc;
    wc.hInstance     = hInst;
    wc.lpszClassName = L"PratfallTrainerOverlay";
    wc.hCursor       = LoadCursor(nullptr, IDC_ARROW);
    RegisterClassExW(&wc);

    HWND wnd = CreateWindowExW(
        WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_LAYERED,
        L"PratfallTrainerOverlay", L"",
        WS_POPUP, 0, 0, 1920, 1080,
        nullptr, nullptr, hInst, nullptr);

    if (wnd) {
        SetLayeredWindowAttributes(wnd, 0, 0, LWA_ALPHA);
        ShowWindow(wnd, SW_SHOW);
        UpdateWindow(wnd);
        LOG("Overlay window created: 0x%p", wnd);
    } else {
        LOG("CreateWindowExW failed: %u", GetLastError());
    }
    return wnd;
}

// ============= D3D11 + ImGui Init (must run in render thread!) =============
bool InitD3D11() {
    DXGI_SWAP_CHAIN_DESC sd = {};
    sd.BufferCount = 1;
    sd.BufferDesc.Format = DXGI_FORMAT_R8G8B8A8_UNORM;
    sd.BufferDesc.Width  = 1920;
    sd.BufferDesc.Height = 1080;
    sd.BufferUsage  = DXGI_USAGE_RENDER_TARGET_OUTPUT;
    sd.OutputWindow = g_overlayWnd;
    sd.SampleDesc.Count = 1;
    sd.Windowed    = TRUE;
    sd.SwapEffect  = DXGI_SWAP_EFFECT_DISCARD;

    D3D_FEATURE_LEVEL fl;
    HRESULT hr = D3D11CreateDeviceAndSwapChain(
        nullptr, D3D_DRIVER_TYPE_HARDWARE, nullptr, 0,
        nullptr, 0, D3D11_SDK_VERSION, &sd,
        &g_swapChain, &g_d3dDevice, &fl, &g_d3dCtx);

    if (FAILED(hr)) {
        LOG("D3D11CreateDeviceAndSwapChain failed: 0x%08X", hr);
        return false;
    }
    LOG("D3D11 device OK, FL=0x%X", fl);

    ID3D11Texture2D* bb = nullptr;
    g_swapChain->GetBuffer(0, __uuidof(ID3D11Texture2D), (void**)&bb);
    if (!bb) { LOG("GetBuffer failed"); return false; }
    hr = g_d3dDevice->CreateRenderTargetView(bb, nullptr, &g_rtv);
    bb->Release();
    if (FAILED(hr)) { LOG("CreateRTV failed: 0x%08X", hr); return false; }

    LOG("D3D11 init complete");
    return true;
}

bool InitImGui() {
    IMGUI_CHECKVERSION();
    ImGui::CreateContext();
    ImGui::GetIO().IniFilename = nullptr;
    ImGui::GetIO().Fonts->AddFontDefault();
    ImGui::StyleColorsDark();

    if (!ImGui_ImplWin32_Init(g_overlayWnd)) { LOG("Win32_Init failed"); return false; }
    if (!ImGui_ImplDX11_Init(g_d3dDevice, g_d3dCtx)) { LOG("DX11_Init failed"); return false; }

    LOG("ImGui init complete");
    return true;
}

// ============= Render =============
void RenderFrame() {
    // Sync position
    if (Trainer::g_gameWindow && IsWindow(Trainer::g_gameWindow)) {
        RECT gr, wr;
        GetWindowRect(Trainer::g_gameWindow, &gr);
        GetWindowRect(g_overlayWnd, &wr);
        int gw = gr.right - gr.left, gh = gr.bottom - gr.top;
        int ww = wr.right - wr.left, wh = wr.bottom - wr.top;
        if (gw > 0 && gh > 0 && (gr.left != wr.left || gr.top != wr.top || gw != ww || gh != wh)) {
            SetWindowPos(g_overlayWnd, HWND_TOPMOST,
                gr.left, gr.top, gw, gh, SWP_SHOWWINDOW);
        }
    }

    // Toggle click-through
    LONG ex = GetWindowLongW(g_overlayWnd, GWL_EXSTYLE);
    LONG want = Trainer::menuVisible.load()
        ? ((ex & ~WS_EX_TRANSPARENT) | WS_EX_LAYERED)
        : (ex | WS_EX_TRANSPARENT | WS_EX_LAYERED);
    if (ex != want) {
        SetWindowLongW(g_overlayWnd, GWL_EXSTYLE, want);
        SetWindowPos(g_overlayWnd, nullptr, 0, 0, 0, 0,
            SWP_NOMOVE | SWP_NOSIZE | SWP_NOREDRAW | SWP_FRAMECHANGED);
    }

    // Alpha: nearly invisible when hidden, fully opaque when visible
    SetLayeredWindowAttributes(g_overlayWnd, 0,
        Trainer::menuVisible.load() ? 255 : 1, LWA_ALPHA);

    ImGui_ImplDX11_NewFrame();
    ImGui_ImplWin32_NewFrame();
    ImGui::NewFrame();

    Menu::Render();

    ImGui::Render();
    g_d3dCtx->OMSetRenderTargets(1, &g_rtv, nullptr);
    float c[4] = { 0, 0, 0, 0 };
    g_d3dCtx->ClearRenderTargetView(g_rtv, c);
    ImGui_ImplDX11_RenderDrawData(ImGui::GetDrawData());
    g_swapChain->Present(1, 0);
}

// ============= Keyboard Hook =============
LRESULT CALLBACK LowLevelKBProc(int nCode, WPARAM wParam, LPARAM lParam) {
    if (nCode == HC_ACTION && wParam == WM_KEYDOWN) {
        KBDLLHOOKSTRUCT* kb = (KBDLLHOOKSTRUCT*)lParam;
        switch (kb->vkCode) {
        case VK_F1:  Trainer::menuVisible = !Trainer::menuVisible; break;
        case VK_F2:  Trainer::bGodMode          = !Trainer::bGodMode; break;
        case VK_F3:  Trainer::bSuperJump        = !Trainer::bSuperJump; break;
        case VK_F4:  Trainer::bZeroGravity      = !Trainer::bZeroGravity; break;
        case VK_F5:  Trainer::bSpeedX3          = !Trainer::bSpeedX3; break;
        case VK_F6:  Trainer::bUnlockAppearances = !Trainer::bUnlockAppearances; break;
        case VK_F7:  Trainer::bFreezeTimer      = !Trainer::bFreezeTimer; break;
        case VK_F8:  Trainer::bWallhack         = !Trainer::bWallhack; break;
        case VK_END: g_running = false; break;
        }
    }
    return CallNextHookEx(g_kbHook, nCode, wParam, lParam);
}

// ============= Render Thread (owns D3D11) =============
DWORD WINAPI RenderThread(LPVOID) {
    LOG("RenderThread started");

    // COM init (required for DXGI on secondary threads)
    CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);

    // Attach to the input desktop
    HDESK hDesk = OpenInputDesktop(0, FALSE, GENERIC_READ);
    if (hDesk) {
        SetThreadDesktop(hDesk);
        CloseDesktop(hDesk);
    }

    // Pump messages first to ensure window is realized
    MSG msg;
    for (int i = 0; i < 10; i++) {
        while (PeekMessageW(&msg, g_overlayWnd, 0, 0, PM_REMOVE)) {
            TranslateMessage(&msg);
            DispatchMessageW(&msg);
        }
        Sleep(10);
    }

    LOG("Initializing D3D11 in render thread...");
    if (!InitD3D11()) { LOG("FATAL: D3D11 init failed"); return 1; }
    g_d3dReady = true;

    LOG("Initializing ImGui...");
    if (!InitImGui()) { LOG("FATAL: ImGui init failed"); return 2; }
    g_imguiReady = true;

    LOG("Entering render loop");
    int fc = 0;
    while (g_running) {
        while (PeekMessageW(&msg, nullptr, 0, 0, PM_REMOVE)) {
            if (msg.message == WM_QUIT) { g_running = false; break; }
            TranslateMessage(&msg);
            DispatchMessageW(&msg);
        }
        if (!g_running) break;
        RenderFrame();
        fc++;
        if (fc == 1) LOG("First frame rendered OK");
        if (fc % 120 == 0) LOG("Frame %d, menu=%d", fc, Trainer::menuVisible.load());
    }

    LOG("RenderThread exiting (%d frames)", fc);

    // Cleanup
    g_imguiReady = false;
    g_d3dReady = false;
    ImGui_ImplDX11_Shutdown();
    ImGui_ImplWin32_Shutdown();
    ImGui::DestroyContext();
    if (g_rtv) { g_rtv->Release(); g_rtv = nullptr; }
    if (g_swapChain) { g_swapChain->Release(); g_swapChain = nullptr; }
    if (g_d3dCtx) { g_d3dCtx->Release(); g_d3dCtx = nullptr; }
    if (g_d3dDevice) { g_d3dDevice->Release(); g_d3dDevice = nullptr; }
    if (g_overlayWnd) { DestroyWindow(g_overlayWnd); g_overlayWnd = nullptr; }

    LOG("Cleanup done");
    return 0;
}

// ============= DllMain =============
BOOL APIENTRY DllMain(HMODULE hModule, DWORD dwReason, LPVOID) {
    if (dwReason == DLL_PROCESS_ATTACH) {
        DisableThreadLibraryCalls(hModule);
        g_log = fopen("D:\\Steam\\steamapps\\common\\Pratfall\\NativeTrainer\\trainer_debug.log", "w");
        LOG("=== DLL loaded 0x%p ===", hModule);

        // Find game window
        EnumWindows([](HWND hwnd, LPARAM) -> BOOL {
            if (!IsWindowVisible(hwnd)) return TRUE;
            wchar_t buf[256];
            GetWindowTextW(hwnd, buf, 255);
            if (wcsstr(buf, L"Pratfall")) { Trainer::g_gameWindow = hwnd; return FALSE; }
            return TRUE;
        }, 0);

        if (!Trainer::g_gameWindow) {
            Trainer::g_gameWindow = GetForegroundWindow();
            LOG("Using foreground: 0x%p", Trainer::g_gameWindow);
        } else {
            LOG("Found Pratfall window: 0x%p", Trainer::g_gameWindow);
        }

        if (!Trainer::g_gameWindow) { LOG("FATAL: no window"); return TRUE; }

        // Create overlay window
        g_overlayWnd = CreateOverlayWindow((HINSTANCE)hModule);
        if (!g_overlayWnd) return TRUE;

        // Global keyboard hook
        g_kbHook = SetWindowsHookExW(WH_KEYBOARD_LL, LowLevelKBProc, (HINSTANCE)hModule, 0);
        LOG("KB hook: %s", g_kbHook ? "OK" : "FAILED");

        // Start render thread (D3D11 + ImGui init happens there!)
        g_running = true;
        HANDLE ht = CreateThread(nullptr, 0, RenderThread, nullptr, 0, nullptr);
        if (ht) CloseHandle(ht);
        else LOG("CreateThread failed: %u", GetLastError());

        Trainer::initialized = true;
        LOG("=== Init done (D3D11 pending in thread) ===");
    }
    else if (dwReason == DLL_PROCESS_DETACH) {
        LOG("=== Unloading ===");
        g_running = false;
        Sleep(300);
        if (g_kbHook) UnhookWindowsHookEx(g_kbHook);
        if (g_log) { LOG("Bye"); fclose(g_log); g_log = nullptr; }
    }
    return TRUE;
}
