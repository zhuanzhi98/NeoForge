#pragma once
#include <windows.h>
#include <vector>
#include <string>

// ============= 进程操作 =============
namespace 内存 {

// 打开游戏进程
bool 打开进程();
void 关闭进程();

// 读写内存
bool 读(DWORD_PTR 地址, void* 缓冲, SIZE_T 大小);
bool 写(DWORD_PTR 地址, const void* 数据, SIZE_T 大小);

template<typename T> T 读值(DWORD_PTR 地址) { T v; 读(地址, &v, sizeof(T)); return v; }
template<typename T> bool 写值(DWORD_PTR 地址, T 值) { return 写(地址, &值, sizeof(T)); }

// 内存页信息
struct 页面信息 { DWORD_PTR 起始; SIZE_T 大小; DWORD 保护; };
std::vector<页面信息> 枚举页面();

// 获取模块基址
DWORD_PTR 模块基址(const wchar_t* 模块名);

// 特征码扫描 (AOB = Array of Bytes)
// pattern: "48 8B ? ? 48 8D ? ? E8"
// 返回匹配地址，0=未找到
DWORD_PTR 特征码扫描(const char* 特征码, DWORD_PTR 起始, DWORD_PTR 大小);

// 多级指针解析
// base + offsets[0]] + offsets[1]] + ...
DWORD_PTR 解析指针(DWORD_PTR 基址, const std::vector<DWORD_PTR>& 偏移);

// 获取进程句柄（给物品扫描等模块用）
HANDLE 获取句柄();

} // namespace 内存
