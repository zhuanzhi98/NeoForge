#include <windows.h>
#include <stdio.h>

BOOL APIENTRY DllMain(HMODULE hModule, DWORD dwReason, LPVOID lpReserved) {
    if (dwReason == DLL_PROCESS_ATTACH) {
        DisableThreadLibraryCalls(hModule);
        
        // Write a log file to confirm we're inside the process
        FILE* f = fopen("D:\\test_inject_log.txt", "w");
        if (f) {
            fprintf(f, "Test DLL injected successfully!\n");
            fprintf(f, "Module: 0x%p\n", hModule);
            fclose(f);
        }
        
        // Also try MessageBox for visual confirmation
        MessageBoxA(NULL, "DLL injected OK!", "TestInject", MB_OK | MB_SYSTEMMODAL);
    }
    return TRUE;
}
