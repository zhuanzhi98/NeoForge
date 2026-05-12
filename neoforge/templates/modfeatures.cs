// ============================================================
// NeoForge ModFeatures — Cecil 嵌入型模板
// 零外部依赖 · 纯 System.Reflection · 120帧延迟初始化
// ============================================================

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;

namespace NeoForge
{
    public static class ModFeatures
    {
        // ===== Win32 API =====
        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);
        static bool IsKeyDown(int vk) => (GetAsyncKeyState(vk) & 0x8000) != 0;

        // ===== 功能开关 =====
        static bool _godMode = false;
        static bool _superJump = false;
        static bool _zeroGravity = false;
        static bool _tripleSpeed = false;
        static bool _unlockCosmetics = false;
        static bool _freezeTimer = false;
        static bool _wallhack = false;
        static bool _itemSpawner = false;

        // ===== 反射缓存 =====
        static Type _playerType = null;
        static PropertyInfo _localPlayerProp = null;
        static bool _initDone = false;
        static int _frameCount = 0;
        static bool _menuVisible = false;

        // ===== 物品列表 =====
        static List<string> _itemList = new List<string>();
        static int _selectedItem = 0;

        // ===== 每帧调用入口 =====
        public static void OnFrame()
        {
            _frameCount++;
            if (!_initDone && _frameCount > 120)
            {
                Init();
                _initDone = true;
            }
            if (!_initDone) return;
            if (_frameCount % 2 == 0) HandleKeys();
            if (_frameCount % 2 == 0) ApplyFeatures();
            if (_frameCount % 30 == 0) RenderMenu();
        }

        // ===== 初始化 =====
        static void Init()
        {
            try
            {
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                    foreach (var t in asm.GetTypes())
                        if (t.Name == "Player" || t.Name.EndsWith(".Player"))
                        {
                            _playerType = t;
                            _localPlayerProp = t.GetProperty("LocalPlayer",
                                BindingFlags.Public | BindingFlags.Static);
                            break;
                        }
                InitItemList();
                Console.WriteLine("[NeoForge] Ready - " + _itemList.Count + " items");
            }
            catch (Exception ex)
            {
                Console.WriteLine("[NeoForge] Init error: " + ex.Message);
            }
        }

        // ===== 按键处理 =====
        static void HandleKeys()
        {
            if (IsKeyDown(0x70)) { _menuVisible = !_menuVisible; Thread.Sleep(200); }
            if (IsKeyDown(0x71)) { Toggle(ref _godMode, "上帝模式"); }
            if (IsKeyDown(0x72)) { Toggle(ref _superJump, "超级跳跃"); }
            if (IsKeyDown(0x73)) { Toggle(ref _zeroGravity, "零重力"); }
            if (IsKeyDown(0x74)) { Toggle(ref _tripleSpeed, "三倍速"); }
            if (IsKeyDown(0x75)) { Toggle(ref _unlockCosmetics, "解锁外观"); }
            if (IsKeyDown(0x76)) { Toggle(ref _freezeTimer, "冻结计时"); }
            if (IsKeyDown(0x77)) { Toggle(ref _wallhack, "穿墙模式"); }
            if (IsKeyDown(0x78)) { Toggle(ref _itemSpawner, "道具生成"); }
            HandleItemKeys();
        }

        static void Toggle(ref bool flag, string name)
        {
            flag = !flag;
            Console.WriteLine("[NeoForge] " + name + ": " + (flag ? "ON" : "OFF"));
            Thread.Sleep(200);
        }

        // ===== 功能应用 =====
        static void ApplyFeatures()
        {
            if (_playerType == null) return;
            try
            {
                var player = _localPlayerProp?.GetValue(null);
                if (player == null) return;

                if (_godMode) ApplyGodMode(player);
                if (_superJump || _zeroGravity) ApplyGravity(player);
                if (_tripleSpeed) ApplySpeed(player);
                if (_unlockCosmetics) ApplyCosmetics(player);
                if (_wallhack) ApplyWallhack(player);
            }
            catch { }
        }

        // ===== 上帝模式 =====
        static void ApplyGodMode(object player)
        {
            try
            {
                var hpGetter = player.GetType().GetMethod("get_HitPointsComponent",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (hpGetter == null) return;
                var hp = hpGetter.Invoke(player, null);
                if (hp == null) return;
                hp.GetType().GetField("HasInfiniteHitPoints")?.SetValue(hp, true);
            }
            catch { }
        }

        // ===== 重力控制 =====
        static float _defaultGravity = 1f;
        static void ApplyGravity(object player)
        {
            try
            {
                var f = player.GetType().GetField("GravityScale",
                    BindingFlags.Public | BindingFlags.Instance);
                if (f == null) return;
                if (_zeroGravity) f.SetValue(player, 0f);
                else if (_superJump) f.SetValue(player, _defaultGravity * 0.3f);
                else f.SetValue(player, _defaultGravity);
            }
            catch { }
        }

        // ===== 速度控制 =====
        static float _defaultSpeed = 0f;
        static void ApplySpeed(object player)
        {
            try
            {
                var f = player.GetType().GetField("Speed",
                    BindingFlags.Public | BindingFlags.Instance);
                if (f == null) return;
                if (_defaultSpeed <= 0) _defaultSpeed = (float)f.GetValue(player);
                f.SetValue(player, _tripleSpeed ? _defaultSpeed * 3f : _defaultSpeed);
            }
            catch { }
        }

        // ===== 外观解锁 =====
        static bool _cosmeticsDone = false;
        static void ApplyCosmetics(object player)
        {
            if (_cosmeticsDone) return;
            try
            {
                var mgrType = FindType("CosmeticManager") ?? FindType("CosmeticUnlockManager");
                if (mgrType == null) return;
                var instance = mgrType.GetProperty("Instance",
                    BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
                mgrType.GetMethod("UnlockAll",
                    BindingFlags.Public | BindingFlags.Instance)?.Invoke(instance, null);
                _cosmeticsDone = true;
            }
            catch { }
        }

        // ===== 穿墙 =====
        static uint _origCollision = 0;
        static void ApplyWallhack(object player)
        {
            try
            {
                var f = player.GetType().GetField("CollisionLayer",
                    BindingFlags.Public | BindingFlags.Instance);
                if (f == null) return;
                if (_origCollision == 0) _origCollision = (uint)f.GetValue(player);
                f.SetValue(player, _wallhack ? 0u : _origCollision);
            }
            catch { }
        }

        // ===== 道具系统 =====
        static void InitItemList()
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                foreach (var t in asm.GetTypes())
                    if (t.Name.StartsWith("Item") && !t.IsAbstract)
                        _itemList.Add(t.Name);
        }

        static void HandleItemKeys()
        {
            if (!_itemSpawner || _itemList.Count == 0) return;
            if (IsKeyDown(0x26)) { _selectedItem = Math.Max(0, _selectedItem - 1); Thread.Sleep(100); }
            if (IsKeyDown(0x28)) { _selectedItem = Math.Min(_itemList.Count - 1, _selectedItem + 1); Thread.Sleep(100); }
            if (IsKeyDown(0x0D)) { SpawnItem(_selectedItem); Thread.Sleep(500); }
        }

        static void SpawnItem(int index)
        {
            var itemName = _itemList[index];
            var player = _localPlayerProp?.GetValue(null);
            var inv = player?.GetType().GetProperty("InventoryComponent",
                BindingFlags.Public | BindingFlags.Instance)?.GetValue(player);
            var itemType = FindType(itemName);
            var item = Activator.CreateInstance(itemType);
            inv?.GetType().GetMethod("GiveItem",
                BindingFlags.Public | BindingFlags.Instance)?.Invoke(inv, new[] { item });
        }

        // ===== 菜单渲染 =====
        static void RenderMenu()
        {
            if (!_menuVisible) return;
            Console.WriteLine();
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine("|     NeoForge 修改器 v1.0          |");
            Console.WriteLine("+----------------------------------+");
            PrintItem("F2 上帝模式", _godMode);
            PrintItem("F3 超级跳跃", _superJump);
            PrintItem("F4 零重力", _zeroGravity);
            PrintItem("F5 三倍速", _tripleSpeed);
            PrintItem("F6 解锁外观", _unlockCosmetics);
            PrintItem("F7 冻结计时", _freezeTimer);
            PrintItem("F8 穿墙模式", _wallhack);
            PrintItem("F9 道具生成", _itemSpawner);
            Console.WriteLine("+----------------------------------+");
        }

        static void PrintItem(string label, bool state)
        {
            Console.WriteLine("| " + label + "         [" + (state ? "ON" : "OFF") + "] |");
        }

        static Type FindType(string name)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                foreach (var t in asm.GetTypes())
                    if (t.Name == name || (t.FullName?.EndsWith("." + name) == true))
                        return t;
            return null;
        }
    }
}
