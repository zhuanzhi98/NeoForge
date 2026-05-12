// -*- coding: utf-8 -*-
// Pratfall 完整道具数据库 — 物品ID枚举 + 外观字符串
#include "globals.h"
#include "memory.h"
#include <vector>
#include <cstring>
#include <algorithm>

namespace Trainer {

std::vector<ItemEntry> g_ItemDatabase = {

    // ══════════ 🍖 食物 (ID 200~206) ══════════
    { "ItemFoodHam",           "火腿",              "食物",   200 },
    { "ItemFoodCannedTuna",    "金枪鱼罐头",        "食物",   201 },
    { "ItemFoodMilk",          "牛奶",              "食物",   202 },
    { "ItemFoodFreezePop",     "冰棒",              "食物",   203 },
    { "ItemFoodGrapeJuice",    "葡萄汁",            "食物",   204 },
    { "ItemFoodDeepDishPizza", "深盘披萨",          "食物",   205 },
    { "ItemFoodSqueakers",     "吱吱鼠",            "食物",   206 },

    // ══════════ 🧪 投掷物/魔法豆 (ID 300~313) ══════════
    { "ItemDingus",          "基础物品",            "投掷物", 300 },
    { "ItemArchBean",        "拱形豆",              "魔法豆", 301 },
    { "ItemTrineBean",       "三角豆",              "魔法豆", 302 },
    { "ItemSproutPod",       "发芽荚",              "魔法豆", 303 },
    { "ItemFoamJar",         "泡沫罐",              "投掷物", 304 },
    { "ItemCheeseBomb",      "奶酪炸弹",            "投掷物", 305 },
    { "ItemCloudBomb",       "云朵炸弹",            "投掷物", 306 },
    { "ItemBomb",            "炸弹",                "投掷物", 308 },
    { "ItemBeachBomb",       "沙滩炸弹",            "投掷物", 309 },
    { "ItemBoomStick",       "爆竹",                "投掷物", 310 },
    { "ItemTimeBomb",        "定时炸弹",            "投掷物", 311 },
    { "ItemPopFrog",         "弹跳蛙",              "投掷物", 312 },
    { "ItemLongRangeWarp",   "远程传送",            "功能",   313 },

    // ══════════ 🔫 发射器/武器 (ID 314~320) ══════════
    { "ItemExtractor",         "提取器",            "发射器", 314 },
    { "ItemMegaphone",         "扩音器",            "发射器", 315 },
    { "ItemFlareGun",          "信号枪",            "发射器", 316 },
    { "ItemDrillLauncher",     "钻头发射器",        "发射器", 317 },
    { "ItemFoamCannon",        "泡沫炮",            "发射器", 318 },
    { "ItemBeamBlaster",       "光束枪",            "发射器", 319 },
    { "ItemZiplineLauncher",   "滑索发射器",        "发射器", 320 },

    // ══════════ 🧱 材质 (ID 400~416) ══════════
    { "MaterialStone",       "石头材质",            "材质",   400 },
    { "MaterialCrystals",    "水晶材质",            "材质",   401 },
    { "MaterialRockHard",    "硬岩材质",            "材质",   402 },
    { "MaterialRockSoft",    "软岩材质",            "材质",   403 },
    { "MaterialIce",         "冰材质",              "材质",   404 },
    { "MaterialFoam",        "泡沫材质",            "材质",   405 },
    { "MaterialRubber",      "橡胶材质",            "材质",   406 },
    { "MaterialBridge",      "桥梁材质",            "材质",   407 },
    { "MaterialLava",        "岩浆材质",            "材质",   408 },
    { "MaterialObsidian",    "黑曜石材质",          "材质",   409 },
    { "MaterialTasty",       "美味材质",            "材质",   410 },
    { "MaterialExplosive",   "爆炸材质",            "材质",   411 },
    { "MaterialSnow",        "雪材质",              "材质",   412 },
    { "MaterialClouds",      "云材质",              "材质",   413 },
    { "MaterialCarpet",      "地毯材质",            "材质",   414 },
    { "MaterialIceHard",     "硬冰材质",            "材质",   415 },
    { "MaterialRockAsh",     "灰岩材质",            "材质",   416 },

    // ══════════ ⚠️ 陷阱 (ID 101~104) ══════════
    { "HazardMine",          "地雷陷阱",            "陷阱",   101 },
    { "HazardDiggingTrap",   "挖掘陷阱",            "陷阱",   102 },
    { "HazardBonkShroom",    "毒蘑菇",              "陷阱",   103 },
    { "HazardLavaBubble",    "岩浆泡",              "陷阱",   104 },

    // ══════════ 🌿 植物 (ID 105~107) ══════════
    { "PlantCucumber",       "黄瓜",                "植物",   105 },
    { "PlantWildMint",       "野薄荷",              "植物",   106 },
    { "PlantSplashberry",    "浆果",                "植物",   107 },

    // ══════════ 其他 ══════════
    { "Pickaxe",             "镐子",                "工具",   0 },
    { "Glowstick",           "发光棒",              "工具",   0 },
    { "Crown",               "皇冠",                "特殊",   0 },
    { "Bat",                 "蝙蝠",                "敌人",   0 },
    { "Goblin",              "哥布林",              "敌人",   0 },
    { "Worm",                "蠕虫",                "敌人",   0 },
    { "Hydrant",             "消防栓",              "功能",   0 },
    { "HealthPotion",        "生命药水",            "功能",   0 },
    { "TreasureChest",       "宝箱",                "功能",   0 },
    { "Camera",              "相机",                "功能",   0 },

    // ══════════ 🎨 外观 ══════════
    { "COSMETIC_HAT_02",     "牛仔帽",            "帽子",   0 },
    { "COSMETIC_HAT_03",     "棒球帽",            "帽子",   0 },
    { "COSMETIC_HAT_04",     "礼帽",              "帽子",   0 },
    { "COSMETIC_HAT_06",     "皇冠帽",            "帽子",   0 },
    { "COSMETIC_HAT_08",     "巫师帽",            "帽子",   0 },
    { "COSMETIC_HAT_SUPPORTER","支持者帽",        "帽子",   0 },
    { "COSMETIC_EYES_02",    "圆眼",              "眼睛",   0 },
    { "COSMETIC_EYES_05",    "猫眼",              "眼睛",   0 },
    { "COSMETIC_EARS_02",    "猫耳",              "耳朵",   0 },
    { "COSMETIC_EARS_05",    "精灵耳",            "耳朵",   0 },
    { "COSMETIC_NOSE_04",    "猪鼻",              "鼻子",   0 },
    { "COSMETIC_SHIRT_02",   "条纹衫",            "上衣",   0 },
    { "COSMETIC_SHIRT_SUPPORTER","支持者衫",      "上衣",   0 },
    { "COSMETIC_EYEBROWS_02","浓眉",              "眉毛",   0 },
    { "COSMETIC_EYELIDS_02", "双眼皮",            "眼皮",   0 },
    { "COSMETIC_TEETH_02",   "尖牙",              "牙齿",   0 },
};

// ============= 辅助：在缓冲区中搜索字符串 =============
static int ScanBufForString(const BYTE* buf, SIZE_T sz, const char* needle, size_t nLen,
                             std::vector<DWORD_PTR>& results, DWORD_PTR base, int maxResults) {
    int found = 0;
    for (SIZE_T off = 0; off + nLen <= sz; off++) {
        if (memcmp(buf + off, needle, nLen) == 0) {
            bool boundary = true;
            if (off > 0 && isalnum((unsigned char)buf[off - 1])) boundary = false;
            if (off + nLen < sz && isalnum((unsigned char)buf[off + nLen])) boundary = false;
            if (boundary) {
                results.push_back(base + off);
                if (++found >= maxResults) return found;
            }
        }
    }
    return found;
}

// ============= 扫描：整数 + 字符串双模式 =============
int ScanItemStrings(const char* itemId, int numericId, std::vector<DWORD_PTR>& results) {
    results.clear();
    HANDLE hProc = 内存::获取句柄();
    if (!hProc) return 0;

    DWORD_PTR dllBase = 内存::模块基址(L"Pratfall.dll");
    size_t idLen = itemId ? strlen(itemId) : 0;

    // ── 模式 A：字符串扫描 DLL 模块（所有物品都先试字符串）──
    if (idLen >= 3 && dllBase) {
        DWORD_PTR addr = dllBase, end = dllBase + 32ULL * 1024 * 1024; // DLL 32MB
        int pages = 0;
        while (addr < end && pages < 3000) {
            MEMORY_BASIC_INFORMATION mbi;
            if (!VirtualQueryEx(hProc, (LPCVOID)addr, &mbi, sizeof(mbi))) break;
            if (mbi.State == MEM_COMMIT && mbi.Protect & (PAGE_READONLY | PAGE_READWRITE | PAGE_EXECUTE_READ | PAGE_EXECUTE_READWRITE)) {
                SIZE_T sz = std::min(mbi.RegionSize, (SIZE_T)(128 * 1024));
                std::vector<BYTE> buf(sz);
                if (内存::读((DWORD_PTR)mbi.BaseAddress, buf.data(), sz)) {
                    int n = ScanBufForString(buf.data(), sz, itemId, idLen, results,
                                             (DWORD_PTR)mbi.BaseAddress, 20);
                    if (n > 0 && results.size() >= 20) goto done;
                }
                pages++;
            }
            addr = (DWORD_PTR)mbi.BaseAddress + mbi.RegionSize;
        }
    }

    // ── 模式 B：整数扫描（numericId > 0）──
    if (numericId > 0) {
        // 先扫 DLL 数据段（枚举常量表）
        if (dllBase) {
            DWORD_PTR addr = dllBase, end = dllBase + 32ULL * 1024 * 1024;
            int pages = 0;
            while (addr < end && pages < 2000) {
                MEMORY_BASIC_INFORMATION mbi;
                if (!VirtualQueryEx(hProc, (LPCVOID)addr, &mbi, sizeof(mbi))) break;
                if (mbi.State == MEM_COMMIT && mbi.Protect & (PAGE_READONLY | PAGE_READWRITE)) {
                    SIZE_T sz = std::min(mbi.RegionSize, (SIZE_T)(128 * 1024));
                    std::vector<BYTE> buf(sz);
                    if (内存::读((DWORD_PTR)mbi.BaseAddress, buf.data(), sz)) {
                        for (SIZE_T off = 0; off + 4 <= sz; off++) {
                            int val;
                            memcpy(&val, buf.data() + off, 4);
                            if (val == numericId) {
                                results.push_back((DWORD_PTR)mbi.BaseAddress + off);
                                if (results.size() >= 30) goto done;
                            }
                        }
                    }
                    pages++;
                }
                addr = (DWORD_PTR)mbi.BaseAddress + mbi.RegionSize;
            }
        }

        // 再扫 Mono 堆 + 通用堆
        struct { DWORD_PTR start; SIZE_T size; } regions[] = {
            { 0x200000000ULL, 256ULL * 1024 * 1024 },
            { 0x100000000ULL, 128ULL * 1024 * 1024 },
        };
        for (auto& rgn : regions) {
            DWORD_PTR addr = rgn.start, end = rgn.start + rgn.size;
            int pages = 0;
            while (addr < end && pages < 1500) {
                MEMORY_BASIC_INFORMATION mbi;
                if (!VirtualQueryEx(hProc, (LPCVOID)addr, &mbi, sizeof(mbi))) break;
                if (mbi.State == MEM_COMMIT && mbi.Protect & (PAGE_READWRITE | PAGE_EXECUTE_READWRITE)) {
                    SIZE_T sz = std::min(mbi.RegionSize, (SIZE_T)(128 * 1024));
                    std::vector<BYTE> buf(sz);
                    if (内存::读((DWORD_PTR)mbi.BaseAddress, buf.data(), sz)) {
                        for (SIZE_T off = 0; off + 4 <= sz; off++) {
                            int val;
                            memcpy(&val, buf.data() + off, 4);
                            if (val == numericId) {
                                results.push_back((DWORD_PTR)mbi.BaseAddress + off);
                                if (results.size() >= 50) goto done;
                            }
                        }
                    }
                    pages++;
                }
                addr = (DWORD_PTR)mbi.BaseAddress + mbi.RegionSize;
            }
        }
    }

done:
    return (int)results.size();
}

} // namespace Trainer
