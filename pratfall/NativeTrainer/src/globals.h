#pragma once

#ifndef WIN32_LEAN_AND_MEAN
#define WIN32_LEAN_AND_MEAN
#endif
#include <windows.h>
#include <atomic>
#include <vector>
#include <string>

// ============= Global State =============
namespace Trainer {

inline std::atomic<bool> menuVisible{ false };
inline std::atomic<bool> initialized{ false };

// Game window
inline HWND g_gameWindow = nullptr;

// Feature toggles
inline std::atomic<bool> bGodMode{ false };
inline std::atomic<bool> bSuperJump{ false };
inline std::atomic<bool> bZeroGravity{ false };
inline std::atomic<bool> bSpeedX3{ false };
inline std::atomic<bool> bUnlockAppearances{ false };
inline std::atomic<bool> bFreezeTimer{ false };
inline std::atomic<bool> bWallhack{ false };

// ─── 物品生成 ───
inline bool           bItemSpawnWindow = false;  // 物品窗口开关
inline int            selectedCategory = 0;       // 当前分类
inline int            selectedItem = 0;           // 当前选中物品
inline int            spawnCount = 1;             // 生成数量
inline char           spawnStatus[256] = "";      // 状态消息

// 物品结构
struct ItemEntry {
    const char* id;
    const char* name;
    const char* category;
    int         numericId;  // 游戏内整数 ID（0=无/仅外观）
};
// 物品数据库 (在 items.cpp 中定义)
extern std::vector<ItemEntry> g_ItemDatabase;

// 内存扫描 - 按字符串或整数 ID 搜索
int ScanItemStrings(const char* itemId, int numericId, std::vector<DWORD_PTR>& results);

} // namespace Trainer

// ============= Forward Declarations =============
namespace Menu {
void Render();
}
