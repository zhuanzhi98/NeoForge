#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <tlhelp32.h>
#include <d3d11.h>
#include <imgui.h>
#include <imgui_impl_win32.h>
#include <imgui_impl_dx11.h>
#include <atomic>
#include <stdio.h>
#include "memory.h"
#include "features.h"
#include "globals.h"
#include <vector>
#include <string>

#ifndef DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2
#define DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 ((DPI_AWARENESS_CONTEXT)-4)
#endif

#pragma comment(lib, "d3d11.lib")

extern IMGUI_IMPL_API LRESULT ImGui_ImplWin32_WndProcHandler(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam);

// ============= 日志 =============
static FILE* g_log = nullptr;
#define LOG(fmt, ...) do { fprintf(g_log, fmt "\n", ##__VA_ARGS__); fflush(g_log); } while(0)

// ============= 状态 =============
std::atomic<bool> 菜单可见{ false };
std::atomic<bool> 上帝模式{ false };
std::atomic<bool> 超级跳跃{ false };
std::atomic<bool> 零重力{ false };
std::atomic<bool> 三倍速{ false };
std::atomic<bool> 解锁外观{ false };
std::atomic<bool> 冻结计时{ false };
std::atomic<bool> 穿墙模式{ false };

static HHOOK           键盘钩子     = nullptr;
static HWND            游戏窗口     = nullptr;
static HWND            覆盖窗       = nullptr;
static ID3D11Device*   d3d设备      = nullptr;
static ID3D11DeviceContext* d3d上下文 = nullptr;
static IDXGISwapChain* 交换链       = nullptr;
static ID3D11RenderTargetView* 渲染目标 = nullptr;
static bool            运行中       = true;
static bool            游戏已连接   = false;
static bool            imgui就绪    = false;

// ============= 菜单 =============
static void 渲染开关(const char* 标签, std::atomic<bool>& 变量, const char* 热键) {
    bool v = 变量.load();
    ImGui::TextColored(v ? ImVec4(0,1,0,1) : ImVec4(1,0,0,1), "%s", v ? "开" : "关");
    ImGui::SameLine(80);
    char buf[128];
    snprintf(buf, sizeof(buf), "%s %s", 热键, 标签);
    if (ImGui::Button(buf, ImVec2(250, 0))) 变量.store(!v);
}

static void 渲染菜单() {
    if (!菜单可见.load()) return;
    ImGui::SetNextWindowSize(ImVec2(380, 520), ImGuiCond_FirstUseEver);
    ImGui::Begin("Pratfall 修改器", nullptr, ImGuiWindowFlags_NoResize | ImGuiWindowFlags_NoCollapse);
    ImGui::TextColored(ImVec4(1, 1, 0, 1), "Pratfall 内置修改器 v1.0");
    ImGui::SameLine();
    ImGui::TextColored(游戏已连接 ? ImVec4(0,1,0,1) : ImVec4(1,0,0,1),
        游戏已连接 ? "● 已连接" : "○ 等待游戏");
    // 扫描状态
    if (!功能::玩家是否已定位()) {
        int p = 功能::获取扫描进度();
        if (p > 0) {
            ImGui::SameLine();
            ImGui::TextColored(ImVec4(1, 0.7f, 0, 1), "扫描%d%%", p);
        }
    }
    ImGui::Separator();
    渲染开关("上帝模式",    上帝模式,     "F2");
    { int r=功能::筛选轮次(0),c=功能::当前候选(0); char s[32]; snprintf(s,sizeof(s),"%s",功能::玩家是否已定位()?"✓":(r>0?"筛%d轮/%d":"扫%d"),r,c); ImGui::SameLine(); ImGui::TextColored(ImVec4(0.5f,0.5f,0.5f,1),"%s",s); }
    渲染开关("超级跳跃",    超级跳跃,     "F3");
    { int r=功能::筛选轮次(1),c=功能::当前候选(1); char s[32]; snprintf(s,sizeof(s),"%s",功能::超级跳跃就绪()?"✓":(r>0?"筛%d轮/%d":"扫%d"),r,c); ImGui::SameLine(); ImGui::TextColored(ImVec4(0.5f,0.5f,0.5f,1),"%s",s); }
    渲染开关("零重力",      零重力,       "F4");
    { int r=功能::筛选轮次(2),c=功能::当前候选(2); char s[32]; snprintf(s,sizeof(s),"%s",功能::零重力就绪()?"✓":(r>0?"筛%d轮/%d":"扫%d"),r,c); ImGui::SameLine(); ImGui::TextColored(ImVec4(0.5f,0.5f,0.5f,1),"%s",s); }
    渲染开关("三倍速",      三倍速,       "F5");
    { int r=功能::筛选轮次(3),c=功能::当前候选(3); char s[32]; snprintf(s,sizeof(s),"%s",功能::三倍速就绪()?"✓":(r>0?"筛%d轮/%d":"扫%d"),r,c); ImGui::SameLine(); ImGui::TextColored(ImVec4(0.5f,0.5f,0.5f,1),"%s",s); }
    渲染开关("解锁外观",    解锁外观,     "F6");
    渲染开关("冻结计时",    冻结计时,     "F7");
    渲染开关("穿墙模式",    穿墙模式,     "F8");
    ImGui::Separator();
    ImGui::TextColored(ImVec4(0.5f, 0.5f, 0.5f, 1), "F1: 开关菜单 | F9: 物品生成 | END: 退出");
    ImGui::End();
}

// ============= 物品生成窗口（独立弹出） =============
static void 渲染物品窗口() {
    if (!Trainer::bItemSpawnWindow) return;
    ImGui::SetNextWindowSize(ImVec2(380, 480), ImGuiCond_FirstUseEver);
    ImGui::Begin("物品生成", &Trainer::bItemSpawnWindow);

    // ── 玩家状态（详细调试信息）──
    DWORD_PTR playerAddr = 功能::获取玩家地址();
    if (功能::玩家是否已定位()) {
        ImGui::TextColored(ImVec4(0, 1, 0, 1), "● 玩家锚点: 0x%llX", (unsigned long long)playerAddr);
    } else if (!功能::进程已附加()) {
        ImGui::TextColored(ImVec4(1, 0.3f, 0.3f, 1), "✗ 未附加到游戏进程");
    } else if (功能::区域数量() == 0) {
        ImGui::TextColored(ImVec4(1, 0.7f, 0, 1), "○ 枚举内存区域中...");
    } else {
        int p = 功能::获取扫描进度();
        ImGui::TextColored(ImVec4(1, 0.7f, 0, 1), "○ 扫描 %d%% | 候选:%d | 帧:%d | 区:%d",
            p, 功能::获取候选数(), 功能::获取已扫帧(), 功能::区域数量());
    }
    ImGui::Separator();

    // ── 分类 + 物品列表 ──
    static const char* categories[] = { "全部", "食物", "投掷物", "魔法豆", "发射器", "工具", "材质", "敌人", "植物", "陷阱", "功能", "特殊", "帽子", "眼睛", "耳朵", "鼻子", "上衣", "眉毛", "眼皮", "牙齿" };
    ImGui::Combo("分类", &Trainer::selectedCategory, categories, IM_ARRAYSIZE(categories));

    if (ImGui::BeginListBox("##items", ImVec2(-1, 140))) {
        int idx = 0;
        for (auto& item : Trainer::g_ItemDatabase) {
            if (Trainer::selectedCategory > 0 && strcmp(item.category, categories[Trainer::selectedCategory]) != 0) {
                idx++; continue;
            }
            char label[128];
            snprintf(label, sizeof(label), "[%s] %s", item.category, item.name);
            if (ImGui::Selectable(label, Trainer::selectedItem == idx))
                Trainer::selectedItem = idx;
            idx++;
        }
        ImGui::EndListBox();
    }

    // ── 生成按钮（自动扫描背包并写入）──
    ImGui::InputInt("数量", &Trainer::spawnCount, 1, 10);
    if (Trainer::spawnCount < 1) Trainer::spawnCount = 1;
    if (ImGui::Button("生成物品", ImVec2(-1, 35))) {
        if (!功能::玩家是否已定位()) {
            snprintf(Trainer::spawnStatus, sizeof(Trainer::spawnStatus), "请等待玩家定位完成！");
        } else if (Trainer::selectedItem >= 0 && Trainer::selectedItem < (int)Trainer::g_ItemDatabase.size()) {
            auto& item = Trainer::g_ItemDatabase[Trainer::selectedItem];
            if (item.numericId > 0) {
                bool ok = 功能::自动生成物品(item.numericId, Trainer::spawnCount);
                int slots = 功能::背包槽位数();
                snprintf(Trainer::spawnStatus, sizeof(Trainer::spawnStatus),
                    "[%s] %s (真实槽:%d)",
                    item.name, ok?"已写入":"失败", slots);
            } else {
                snprintf(Trainer::spawnStatus, sizeof(Trainer::spawnStatus),
                    "[%s] 无数字ID", item.name);
            }
        }
    }

    // ── 扫描按钮（保留用于查看匹配）──
    if (ImGui::Button("扫描内存", ImVec2(-1, 25))) {
        if (Trainer::selectedItem >= 0 && Trainer::selectedItem < (int)Trainer::g_ItemDatabase.size()) {
            auto& item = Trainer::g_ItemDatabase[Trainer::selectedItem];
            std::vector<DWORD_PTR> results;
            int found = Trainer::ScanItemStrings(item.id, item.numericId, results);
            snprintf(Trainer::spawnStatus, sizeof(Trainer::spawnStatus),
                found>0?"[%s] 找到%d个匹配":"[%s] ID=%d 未找到",
                item.name, found>0?found:item.numericId);
        }
    }

    if (Trainer::spawnStatus[0])
        ImGui::TextColored(ImVec4(1, 1, 0, 1), "%s", Trainer::spawnStatus);

    ImGui::End();
}

// ============= 查找游戏窗口（按进程名 + PID） =============
static DWORD  游戏PID      = 0;
static HANDLE 游戏进程句柄 = nullptr;

HWND 查找游戏窗口() {
    // 1. 按进程名找到 PID
    HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (snap == INVALID_HANDLE_VALUE) return nullptr;

    PROCESSENTRY32W pe = { sizeof(pe) };
    if (Process32FirstW(snap, &pe)) {
        do {
            if (_wcsicmp(pe.szExeFile, L"Pratfall.exe") == 0) {
                游戏PID = pe.th32ProcessID;
                break;
            }
        } while (Process32NextW(snap, &pe));
    }
    CloseHandle(snap);

    if (!游戏PID) return nullptr;
    LOG("找到进程: Pratfall.exe PID=%u", 游戏PID);

    // 2. 找该进程的主窗口
    struct 枚举数据 { DWORD pid; HWND wnd; } data = { 游戏PID, nullptr };
    EnumWindows([](HWND hwnd, LPARAM lp) -> BOOL {
        auto* d = (枚举数据*)lp;
        DWORD pid = 0;
        GetWindowThreadProcessId(hwnd, &pid);
        if (pid == d->pid && IsWindowVisible(hwnd)) {
            RECT r;
            GetWindowRect(hwnd, &r);
            if ((r.right - r.left) >= 400 && (r.bottom - r.top) >= 300) {
                d->wnd = hwnd;
                return FALSE; // 找到了，停
            }
        }
        return TRUE;
    }, (LPARAM)&data);

    return data.wnd;
}

// ============= 覆盖窗消息处理 =============
LRESULT CALLBACK 覆盖窗消息处理(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam) {
    if (imgui就绪 && ImGui_ImplWin32_WndProcHandler(hWnd, msg, wParam, lParam))
        return 0;
    switch (msg) {
    case WM_DESTROY:
        PostQuitMessage(0); return 0;
    case WM_SIZE:
        if (交换链 && wParam != SIZE_MINIMIZED) {
            UINT w = LOWORD(lParam), h = HIWORD(lParam);
            if (w > 0 && h > 0) {
                // 同步 ImGui 显示大小，防止鼠标偏移
                ImGui::GetIO().DisplaySize = ImVec2((float)w, (float)h);
                if (渲染目标) { 渲染目标->Release(); 渲染目标 = nullptr; }
                交换链->ResizeBuffers(0, w, h, DXGI_FORMAT_UNKNOWN, 0);
                ID3D11Texture2D* bb = nullptr;
                if (SUCCEEDED(交换链->GetBuffer(0, __uuidof(ID3D11Texture2D), (void**)&bb)) && bb) {
                    d3d设备->CreateRenderTargetView(bb, nullptr, &渲染目标);
                    bb->Release();
                }
            }
        }
        return 0;
    }
    return DefWindowProcW(hWnd, msg, wParam, lParam);
}

bool 初始化D3D11(HWND hWnd) {
    DXGI_SWAP_CHAIN_DESC sd = {};
    sd.BufferCount = 1;
    sd.BufferDesc.Format = DXGI_FORMAT_R8G8B8A8_UNORM;
    sd.BufferDesc.Width  = 1920;
    sd.BufferDesc.Height = 1080;
    sd.BufferUsage  = DXGI_USAGE_RENDER_TARGET_OUTPUT;
    sd.OutputWindow = hWnd;
    sd.SampleDesc.Count = 1;
    sd.Windowed    = TRUE;
    sd.SwapEffect  = DXGI_SWAP_EFFECT_DISCARD;

    D3D_FEATURE_LEVEL fl;
    HRESULT hr = D3D11CreateDeviceAndSwapChain(
        nullptr, D3D_DRIVER_TYPE_HARDWARE, nullptr, 0,
        nullptr, 0, D3D11_SDK_VERSION, &sd,
        &交换链, &d3d设备, &fl, &d3d上下文);

    if (FAILED(hr)) { LOG("D3D11 初始化失败: 0x%08X", hr); return false; }
    LOG("D3D11 就绪, FL=0x%X", fl);

    ID3D11Texture2D* bb = nullptr;
    交换链->GetBuffer(0, __uuidof(ID3D11Texture2D), (void**)&bb);
    d3d设备->CreateRenderTargetView(bb, nullptr, &渲染目标);
    bb->Release();

    LOG("渲染目标已创建");
    return 渲染目标 != nullptr;
}

bool 初始化ImGui(HWND hWnd) {
    IMGUI_CHECKVERSION();
    ImGui::CreateContext();
    ImGui::GetIO().IniFilename = nullptr;

    // 加载中文字体
    ImGuiIO& io = ImGui::GetIO();
    io.Fonts->AddFontDefault();
    static const ImWchar 中文范围[] = {
        0x0020, 0x00FF,   // 基本拉丁
        0x4E00, 0x9FFF,   // CJK 统一汉字
        0xFF00, 0xFFEF,   // 全角符号
        0,
    };
    ImFontConfig 字体配置 = {};
    字体配置.MergeMode = true;
    io.Fonts->AddFontFromFileTTF("C:\\Windows\\Fonts\\msyh.ttc", 18.0f, &字体配置, 中文范围);
    io.Fonts->Build();

    ImGui::StyleColorsDark();

    if (!ImGui_ImplWin32_Init(hWnd)) { LOG("ImGui Win32 初始化失败"); return false; }
    if (!ImGui_ImplDX11_Init(d3d设备, d3d上下文)) { LOG("ImGui DX11 初始化失败"); return false; }

    LOG("ImGui 就绪");
    return true;
}

// ============= 键盘钩子 =============
LRESULT CALLBACK 键盘处理(int nCode, WPARAM wParam, LPARAM lParam) {
    if (nCode == HC_ACTION && wParam == WM_KEYDOWN) {
        KBDLLHOOKSTRUCT* kb = (KBDLLHOOKSTRUCT*)lParam;
        switch (kb->vkCode) {
        case VK_F1:  菜单可见 = !菜单可见; break;
        case VK_F2:  上帝模式 = !上帝模式; break;
        case VK_F3:  超级跳跃 = !超级跳跃; break;
        case VK_F4:  零重力   = !零重力;   break;
        case VK_F5:  三倍速   = !三倍速;   break;
        case VK_F6:  解锁外观 = !解锁外观; break;
        case VK_F7:  冻结计时 = !冻结计时; break;
        case VK_F8:  穿墙模式 = !穿墙模式; break;
        case VK_F9:  Trainer::bItemSpawnWindow = !Trainer::bItemSpawnWindow; break;
        case VK_END: 运行中   = false;     break;
        }
    }
    return CallNextHookEx(键盘钩子, nCode, wParam, lParam);
}

// ============= 主入口 =============
int WINAPI WinMain(HINSTANCE hInst, HINSTANCE, LPSTR, int) {
    // DPI 感知：用现代 PerMonitorV2 API（Win10 1703+），回退到 SetProcessDPIAware
    {
        HMODULE hUser32 = GetModuleHandleW(L"user32.dll");
        auto pDPI = (BOOL(WINAPI*)(DPI_AWARENESS_CONTEXT))
            GetProcAddress(hUser32, "SetProcessDpiAwarenessContext");
        if (pDPI) {
            pDPI(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
        } else {
            SetProcessDPIAware();
        }
    }

    g_log = fopen("trainer.log", "w");
    LOG("=== Pratfall 修改器 v1.0 ===");

    // 必须先检测到游戏进程
    游戏窗口 = 查找游戏窗口();
    if (!游戏窗口) {
        LOG("未找到 Pratfall 进程，直接退出");
        MessageBoxW(nullptr, L"未检测到 Pratfall.exe 游戏进程！\n\n请先启动 Pratfall 游戏后再运行本修改器。", L"Pratfall 修改器", MB_ICONERROR | MB_OK);
        return 1;
    }
    游戏已连接 = true;
    LOG("游戏窗口: 0x%p", 游戏窗口);
    内存::打开进程();

    // 打开持久进程句柄用于退出检测
    游戏进程句柄 = OpenProcess(SYNCHRONIZE | PROCESS_QUERY_INFORMATION, FALSE, 游戏PID);
    LOG("进程监视句柄: %s", 游戏进程句柄 ? "OK" : "失败");

    // GetWindowRect 直接给屏幕坐标，避免 DPI 转换偏移
    RECT gr;
    GetWindowRect(游戏窗口, &gr);
    int gw = gr.right - gr.left, gh = gr.bottom - gr.top;
    LOG("游戏区域: (%d,%d) %dx%d", gr.left, gr.top, gw, gh);

    // 注册窗口类
    WNDCLASSEXW wc = { sizeof(wc) };
    wc.lpfnWndProc   = 覆盖窗消息处理;
    wc.hInstance     = hInst;
    wc.lpszClassName = L"PratfallTrainer";
    RegisterClassExW(&wc);

    覆盖窗 = CreateWindowExW(
        WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_TRANSPARENT,
        L"PratfallTrainer", L"",
        WS_POPUP, gr.left, gr.top, gw > 0 ? gw : 1920, gh > 0 ? gh : 1080,
        nullptr, nullptr, hInst, nullptr);
    LOG("覆盖窗: 0x%p", 覆盖窗);

    if (!初始化D3D11(覆盖窗)) return 2;
    if (!初始化ImGui(覆盖窗)) return 3;
    imgui就绪 = true;

    // 初始化 DisplaySize 匹配覆盖窗
    RECT crInit;
    GetClientRect(覆盖窗, &crInit);
    ImGui::GetIO().DisplaySize = ImVec2((float)(crInit.right - crInit.left), (float)(crInit.bottom - crInit.top));

    SetLayeredWindowAttributes(覆盖窗, RGB(255, 0, 255), 0, LWA_COLORKEY);
    ShowWindow(覆盖窗, SW_SHOW);
    UpdateWindow(覆盖窗);

    键盘钩子 = SetWindowsHookExW(WH_KEYBOARD_LL, 键盘处理, hInst, 0);
    LOG("键盘钩子: %s", 键盘钩子 ? "已挂载" : "失败");

    LOG("进入渲染循环...");

    MSG msg = {};
    while (运行中) {
        while (PeekMessageW(&msg, nullptr, 0, 0, PM_REMOVE)) {
            if (msg.message == WM_QUIT) { 运行中 = false; break; }
            TranslateMessage(&msg);
            DispatchMessageW(&msg);
        }
        if (!运行中) break;

        // 检测游戏是否退出（WaitForSingleObject 精准检测）
        if (游戏进程句柄 && WaitForSingleObject(游戏进程句柄, 0) == WAIT_OBJECT_0) {
            LOG("游戏进程已退出，修改器自动关闭");
            游戏已连接 = false;
            运行中 = false;
            break;
        }

        // 同步位置（GetWindowRect 屏幕坐标直接对齐）
        RECT r;
        GetWindowRect(游戏窗口, &r);
        int w = r.right - r.left, h = r.bottom - r.top;
        if (w > 0 && h > 0) {
            RECT wr;
            GetWindowRect(覆盖窗, &wr);
            if (r.left != wr.left || r.top != wr.top || w != (wr.right - wr.left) || h != (wr.bottom - wr.top)) {
                SetWindowPos(覆盖窗, HWND_TOPMOST, r.left, r.top, w, h, SWP_SHOWWINDOW);
            }
        }

        // 每帧无条件同步 EX 样式（F1或F9任一开即允许点击）+ DisplaySize
        {
            RECT crLoop;
            GetClientRect(覆盖窗, &crLoop);
            float cw = (float)(crLoop.right - crLoop.left);
            float ch = (float)(crLoop.bottom - crLoop.top);
            if (cw > 0 && ch > 0)
                ImGui::GetIO().DisplaySize = ImVec2(cw, ch);
        }
        bool anyMenuOpen = 菜单可见.load() || Trainer::bItemSpawnWindow;
        LONG want = anyMenuOpen
            ? (WS_EX_TOPMOST | WS_EX_LAYERED | WS_EX_TOOLWINDOW)
            : (WS_EX_TOPMOST | WS_EX_TRANSPARENT | WS_EX_LAYERED | WS_EX_TOOLWINDOW);
        SetWindowLongW(覆盖窗, GWL_EXSTYLE, want);
        SetLayeredWindowAttributes(覆盖窗, RGB(255, 0, 255), 0, LWA_COLORKEY);

        // 渲染
        ImGui_ImplDX11_NewFrame();
        ImGui_ImplWin32_NewFrame();
        ImGui::NewFrame();
        渲染菜单();
        渲染物品窗口();
        ImGui::Render();

        d3d上下文->OMSetRenderTargets(1, &渲染目标, nullptr);
        float c[4] = { 1.0f, 0.0f, 1.0f, 1.0f };
        d3d上下文->ClearRenderTargetView(渲染目标, c);
        ImGui_ImplDX11_RenderDrawData(ImGui::GetDrawData());
        交换链->Present(1, 0);

        if (!菜单可见.load()) Sleep(16);

        // 应用作弊功能
        功能::应用();
    }

    // 清理
    内存::关闭进程();
    if (游戏进程句柄) { CloseHandle(游戏进程句柄); 游戏进程句柄 = nullptr; }
    if (键盘钩子) UnhookWindowsHookEx(键盘钩子);
    ImGui_ImplDX11_Shutdown();
    ImGui_ImplWin32_Shutdown();
    ImGui::DestroyContext();
    if (渲染目标) 渲染目标->Release();
    if (交换链) 交换链->Release();
    if (d3d上下文) d3d上下文->Release();
    if (d3d设备) d3d设备->Release();
    DestroyWindow(覆盖窗);
    LOG("已退出");
    return 0;
}
