#include "memory.h"
#include <tlhelp32.h>
#include <psapi.h>
#include <stdio.h>

namespace 内存 {

static HANDLE 进程句柄 = nullptr;
static DWORD  进程ID   = 0;

// ============= 进程操作 =============
static DWORD 查找进程ID(const wchar_t* 名称) {
    DWORD pid = 0;
    HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (snap == INVALID_HANDLE_VALUE) return 0;
    PROCESSENTRY32W pe = { sizeof(pe) };
    if (Process32FirstW(snap, &pe)) {
        do {
            if (_wcsicmp(pe.szExeFile, 名称) == 0) {
                pid = pe.th32ProcessID;
                break;
            }
        } while (Process32NextW(snap, &pe));
    }
    CloseHandle(snap);
    return pid;
}

bool 打开进程() {
    if (进程句柄) return true;

    进程ID = 查找进程ID(L"Pratfall.exe");
    if (!进程ID) {
        进程ID = 查找进程ID(L"Pratfall.x86_64.exe");
    }
    if (!进程ID) {
        // 搜索任何 Godot 引擎进程
        HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
        if (snap != INVALID_HANDLE_VALUE) {
            PROCESSENTRY32W pe = { sizeof(pe) };
            if (Process32FirstW(snap, &pe)) {
                do {
                    // Pratfall 主进程通常内存较大
                    if (pe.th32ProcessID > 0 && pe.cntThreads > 5) {
                        HANDLE h = OpenProcess(PROCESS_QUERY_INFORMATION | PROCESS_VM_READ,
                            FALSE, pe.th32ProcessID);
                        if (h) {
                            wchar_t path[MAX_PATH];
                            DWORD sz = MAX_PATH;
                            if (QueryFullProcessImageNameW(h, 0, path, &sz)) {
                                if (wcsstr(path, L"Pratfall")) {
                                    进程ID = pe.th32ProcessID;
                                    CloseHandle(h);
                                    break;
                                }
                            }
                            CloseHandle(h);
                        }
                    }
                } while (Process32NextW(snap, &pe));
            }
            CloseHandle(snap);
        }
    }

    if (!进程ID) return false;

    进程句柄 = OpenProcess(
        PROCESS_VM_READ | PROCESS_VM_WRITE | PROCESS_VM_OPERATION | PROCESS_QUERY_INFORMATION,
        FALSE, 进程ID);

    return 进程句柄 != nullptr;
}

void 关闭进程() {
    if (进程句柄) { CloseHandle(进程句柄); 进程句柄 = nullptr; }
    进程ID = 0;
}

// ============= 读写 =============
bool 读(DWORD_PTR 地址, void* 缓冲, SIZE_T 大小) {
    if (!进程句柄) return false;
    SIZE_T 实际读取 = 0;
    return ReadProcessMemory(进程句柄, (LPCVOID)地址, 缓冲, 大小, &实际读取) && 实际读取 == 大小;
}

bool 写(DWORD_PTR 地址, const void* 数据, SIZE_T 大小) {
    if (!进程句柄) return false;
    SIZE_T 实际写入 = 0;
    return WriteProcessMemory(进程句柄, (LPVOID)地址, 数据, 大小, &实际写入) && 实际写入 == 大小;
}

// ============= 页面枚举 =============
std::vector<页面信息> 枚举页面() {
    std::vector<页面信息> 结果;
    if (!进程句柄) return 结果;

    DWORD_PTR addr = 0x10000;
    MEMORY_BASIC_INFORMATION mbi;
    while (VirtualQueryEx(进程句柄, (LPCVOID)addr, &mbi, sizeof(mbi))) {
        if (mbi.State == MEM_COMMIT &&
            (mbi.Protect & (PAGE_READWRITE | PAGE_EXECUTE_READWRITE | PAGE_READONLY))) {
            页面信息 pi;
            pi.起始 = (DWORD_PTR)mbi.BaseAddress;
            pi.大小 = mbi.RegionSize;
            pi.保护 = mbi.Protect;
            if (pi.大小 > 4096)  // 跳过太小的页
                结果.push_back(pi);
        }
        addr = (DWORD_PTR)mbi.BaseAddress + mbi.RegionSize;
        if (addr > 0x7FFFFFFFFFFFULL) break;
    }
    return 结果;
}

// ============= 模块 =============
DWORD_PTR 模块基址(const wchar_t* 模块名) {
    if (!进程句柄) return 0;
    HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPMODULE | TH32CS_SNAPMODULE32, 进程ID);
    if (snap == INVALID_HANDLE_VALUE) return 0;

    MODULEENTRY32W me = { sizeof(me) };
    DWORD_PTR base = 0;
    if (Module32FirstW(snap, &me)) {
        do {
            if (_wcsicmp(me.szModule, 模块名) == 0) {
                base = (DWORD_PTR)me.modBaseAddr;
                break;
            }
        } while (Module32NextW(snap, &me));
    }
    CloseHandle(snap);
    return base;
}

// ============= 特征码扫描 =============
static BYTE 解析十六进制(char c) {
    if (c >= '0' && c <= '9') return c - '0';
    if (c >= 'a' && c <= 'f') return c - 'a' + 10;
    if (c >= 'A' && c <= 'F') return c - 'A' + 10;
    return 0xFF;
}

DWORD_PTR 特征码扫描(const char* 特征码, DWORD_PTR 起始, DWORD_PTR 大小) {
    if (!进程句柄 || !起始 || !大小) return 0;

    // 解析特征码字符串
    std::vector<BYTE> 字节;
    std::string 掩码;
    const char* p = 特征码;
    while (*p) {
        if (*p == ' ') { p++; continue; }
        if (*p == '?') {
            if (*(p + 1) == '?') {
                字节.push_back(0);
                掩码 += '?';
                p += 2;
            } else {
                字节.push_back(0);
                掩码 += '?';
                p++;
            }
        } else if (isxdigit((unsigned char)*p) && isxdigit((unsigned char)*(p + 1))) {
            BYTE b = (解析十六进制(*p) << 4) | 解析十六进制(*(p + 1));
            字节.push_back(b);
            掩码 += 'x';
            p += 2;
        } else {
            p++;
        }
    }

    if (字节.empty()) return 0;

    // 读取目标区域
    std::vector<BYTE> 区域(大小);
    if (!读(起始, 区域.data(), 大小)) return 0;

    // Boyer-Moore 简化扫描
    for (SIZE_T i = 0; i <= 大小 - 字节.size(); i++) {
        bool 匹配 = true;
        for (SIZE_T j = 0; j < 字节.size(); j++) {
            if (掩码[j] == 'x' && 区域[i + j] != 字节[j]) {
                匹配 = false;
                break;
            }
        }
        if (匹配) return 起始 + i;
    }
    return 0;
}

// ============= 多级指针 =============
DWORD_PTR 解析指针(DWORD_PTR 基址, const std::vector<DWORD_PTR>& 偏移) {
    DWORD_PTR addr = 基址;
    for (size_t i = 0; i < 偏移.size(); i++) {
        if (!读(addr, &addr, sizeof(addr))) return 0;
        addr += 偏移[i];
    }
    return addr;
}

} // namespace 内存

// 暴露句柄给其他模块
HANDLE 内存::获取句柄() { return 进程句柄; }
