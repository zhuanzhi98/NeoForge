#include <windows.h>
#include <tlhelp32.h>
#include <stdio.h>

DWORD FindProcessId(const wchar_t* name) {
    DWORD pid = 0;
    HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (snap == INVALID_HANDLE_VALUE) return 0;
    
    PROCESSENTRY32W pe = { sizeof(pe) };
    if (Process32FirstW(snap, &pe)) {
        do {
            if (_wcsicmp(pe.szExeFile, name) == 0) {
                pid = pe.th32ProcessID;
                break;
            }
        } while (Process32NextW(snap, &pe));
    }
    CloseHandle(snap);
    return pid;
}

int wmain(int argc, wchar_t* argv[]) {
    if (argc < 2) {
        wprintf(L"Usage: Injector.exe <dll_path> [process_name]\n");
        wprintf(L"  Default process: Pratfall.exe\n");
        return 1;
    }

    const wchar_t* dllPath = argv[1];
    const wchar_t* processName = argc > 2 ? argv[2] : L"Pratfall.exe";

    wprintf(L"[*] Injecting %s into %s...\n", dllPath, processName);

    // Get DLL path as absolute
    wchar_t fullPath[MAX_PATH];
    if (!GetFullPathNameW(dllPath, MAX_PATH, fullPath, nullptr)) {
        wprintf(L"[!] Failed to resolve DLL path\n");
        return 1;
    }
    wprintf(L"[*] Full DLL path: %s\n", fullPath);

    // Find target process
    DWORD pid = FindProcessId(processName);
    if (!pid) {
        wprintf(L"[!] Process '%s' not found\n", processName);
        return 1;
    }
    wprintf(L"[*] Found process PID: %u\n", pid);

    // Open process
    HANDLE hProc = OpenProcess(PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION | 
                                PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ,
                                FALSE, pid);
    if (!hProc) {
        wprintf(L"[!] OpenProcess failed: %u\n", GetLastError());
        return 1;
    }

    // Allocate memory in target for DLL path
    size_t pathLen = (wcslen(fullPath) + 1) * sizeof(wchar_t);
    LPVOID remoteMem = VirtualAllocEx(hProc, nullptr, pathLen, 
                                       MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
    if (!remoteMem) {
        wprintf(L"[!] VirtualAllocEx failed: %u\n", GetLastError());
        CloseHandle(hProc);
        return 1;
    }

    // Write DLL path
    if (!WriteProcessMemory(hProc, remoteMem, fullPath, pathLen, nullptr)) {
        wprintf(L"[!] WriteProcessMemory failed: %u\n", GetLastError());
        VirtualFreeEx(hProc, remoteMem, 0, MEM_RELEASE);
        CloseHandle(hProc);
        return 1;
    }

    // Get LoadLibraryW address
    auto pLoadLibrary = (LPTHREAD_START_ROUTINE)GetProcAddress(
        GetModuleHandleW(L"kernel32.dll"), "LoadLibraryW");
    if (!pLoadLibrary) {
        wprintf(L"[!] GetProcAddress(LoadLibraryW) failed\n");
        VirtualFreeEx(hProc, remoteMem, 0, MEM_RELEASE);
        CloseHandle(hProc);
        return 1;
    }

    // Create remote thread
    HANDLE hThread = CreateRemoteThread(hProc, nullptr, 0, pLoadLibrary, remoteMem, 0, nullptr);
    if (!hThread) {
        wprintf(L"[!] CreateRemoteThread failed: %u\n", GetLastError());
        VirtualFreeEx(hProc, remoteMem, 0, MEM_RELEASE);
        CloseHandle(hProc);
        return 1;
    }

    // Wait for thread to finish
    WaitForSingleObject(hThread, 5000);
    
    DWORD exitCode = 0;
    GetExitCodeThread(hThread, &exitCode);
    wprintf(L"[+] Injection thread exited with code: %u\n", exitCode);
    wprintf(L"[+] DLL loaded at: 0x%p\n", (void*)exitCode);

    CloseHandle(hThread);
    VirtualFreeEx(hProc, remoteMem, 0, MEM_RELEASE);
    CloseHandle(hProc);

    return 0;
}
