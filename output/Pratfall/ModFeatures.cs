// NeoForge 自动生成 — ModFeatures Cecil 嵌入型
// 目标: Pratfall
// 引擎: godot 4_net
// 日期: 2026-05-12 14:41
// 策略: Cecil Type Clone + _Process IL_0000 call injection
// 特性: 零外部依赖 · 纯 System.Reflection · 120帧延迟初始化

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
        
        // ===== 反射缓存 =====
        static Type _playerType = null;
        static PropertyInfo _localPlayerProp = null;
        static bool _initDone = false;
        static int _frameCount = 0;
        static bool _menuVisible = false;
        
        // ===== 功能开关 =====
        static bool _god_modeMode = false;
        static bool _super_jumpMode = false;
        static bool _zero_gravityMode = false;
        static bool _triple_speedMode = false;
        static bool _unlock_cosmeticsMode = false;
        static bool _freeze_timerMode = false;
        static bool _wallhackMode = false;
        static bool _item_spawnerMode = false;
        
        // ===== 每帧调用入口 (由 Cecil 注入到 LifecycleManager._Process) =====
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
                {
                    foreach (var t in asm.GetTypes())
                    {
                        if (t.Name == "Player" || t.Name.EndsWith(".Player"))
                        {
                            _playerType = t;
                            _localPlayerProp = t.GetProperty("LocalPlayer",
                                BindingFlags.Public | BindingFlags.Static);
                            break;
                        }
                    }
                    if (_playerType != null) break;
                }
                
                Console.WriteLine("[NeoForge] Init OK" + 
                    (_playerType != null ? " - Player found" : ""));
                                if (_itemList.Count == 0) InitItemList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[NeoForge] Init error: " + ex.Message);
            }
        }
        
        // ===== 按键处理 (30Hz) =====
        static void HandleKeys()
        {
            if (IsKeyDown(0x70)) { _menuVisible = !_menuVisible; Thread.Sleep(200); }

            if (IsKeyDown(0x71)) { _godMode = !_godMode; LogToggle("上帝模式", _godMode); Thread.Sleep(200); }

            if (IsKeyDown(0x72)) { _superJump = !_superJump; LogToggle("超级跳跃", _superJump); Thread.Sleep(200); }

            if (IsKeyDown(0x73)) { _zeroGravity = !_zeroGravity; LogToggle("零重力", _zeroGravity); Thread.Sleep(200); }

            if (IsKeyDown(0x74)) { _tripleSpeed = !_tripleSpeed; LogToggle("三倍速", _tripleSpeed); Thread.Sleep(200); }

            if (IsKeyDown(0x75)) { _unlockCosmetics = !_unlockCosmetics; if (_unlockCosmetics) _cosmeticsApplied = false; LogToggle("解锁外观", _unlockCosmetics); Thread.Sleep(200); }

            if (IsKeyDown(0x76)) { _freezeTimer = !_freezeTimer; LogToggle("冻结计时", _freezeTimer); Thread.Sleep(200); }

            if (IsKeyDown(0x77)) { _wallhack = !_wallhack; LogToggle("穿墙模式", _wallhack); Thread.Sleep(200); }

            if (IsKeyDown(0x78)) { _itemSpawner = !_itemSpawner; LogToggle("道具生成", _itemSpawner); Thread.Sleep(200); }
            HandleItemKeys();
        }
        
        // ===== 功能应用 (30Hz) =====
        static void ApplyFeatures()
        {
            if (_playerType == null) return;
            try
            {
                var player = _localPlayerProp?.GetValue(null);
                if (player == null) return;
                if (_god_modeMode) ApplyGodMode(player);
                if (_super_jumpMode) ApplySuperJump(player);
                if (_zero_gravityMode) ApplyZeroGravity(player);
                if (_triple_speedMode) ApplyTripleSpeed(player);
                if (_unlock_cosmeticsMode) ApplyUnlockCosmetics(player);
                if (_freeze_timerMode) ApplyFreezeTimer(player);
                if (_wallhackMode) ApplyWallhack(player);
                if (_item_spawnerMode) ApplyItemSpawner(player);
            }
            catch { }
        }
        

        // ===== 上帝模式 =====
        static bool _godMode = false;
        
        static void ApplyGodMode(object player)
        {
            try
            {
                var hpGetter = player.GetType().GetMethod("get_HitPointsComponent",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (hpGetter == null) return;
                var hp = hpGetter.Invoke(player, null);
                if (hp == null) return;
                
                var infField = hp.GetType().GetField("HasInfiniteHitPoints");
                if (infField != null)
                    infField.SetValue(hp, _godMode);
                
                var currField = hp.GetType().GetField("CurrentHitPoints");
                var maxField = hp.GetType().GetField("MaxHitPoints");
                if (_godMode && currField != null && maxField != null)
                {
                    var maxVal = maxField.GetValue(hp);
                    currField.SetValue(hp, maxVal);
                }
            }
            catch { }
        }

        // ===== 超级跳跃 =====
        static bool _superJump = false;
        
        static void ApplySuperJump(object player)
        {
            try
            {
                var jumpField = player.GetType().GetField("JumpVelocity",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (jumpField == null)
                {
                    jumpField = player.GetType().GetField("_jumpVelocity",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (jumpField != null)
                {
                    float current = (float)jumpField.GetValue(player);
                    float defaultValue = _defaultJumpVelocity > 0 ? _defaultJumpVelocity : current;
                    if (_defaultJumpVelocity <= 0) _defaultJumpVelocity = current;
                    jumpField.SetValue(player, _superJump ? defaultValue * 3.0f : defaultValue);
                }
            }
            catch { }
        }
        static float _defaultJumpVelocity = 0f;

        // ===== 零重力 =====
        static bool _zeroGravity = false;
        
        static void ApplyZeroGravity(object player)
        {
            try
            {
                var gravField = player.GetType().GetField("GravityScale",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (gravField == null)
                {
                    gravField = player.GetType().GetField("_gravityScale",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (gravField != null)
                {
                    gravField.SetValue(player, _zeroGravity ? 0f : 1f);
                }
            }
            catch { }
        }

        // ===== 三倍速 =====
        static bool _tripleSpeed = false;
        static float _defaultSpeed = 0f;
        
        static void ApplySpeed(object player)
        {
            try
            {
                var speedField = player.GetType().GetField("Speed",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (speedField == null)
                {
                    speedField = player.GetType().GetField("_speed",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (speedField == null)
                {
                    speedField = player.GetType().GetField("MoveSpeed",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (speedField != null)
                {
                    float current = (float)speedField.GetValue(player);
                    if (_defaultSpeed <= 0) _defaultSpeed = current;
                    speedField.SetValue(player, _tripleSpeed ? _defaultSpeed * 3f : _defaultSpeed);
                }
            }
            catch { }
        }

        // ===== 解锁外观 =====
        static bool _unlockCosmetics = false;
        static bool _cosmeticsApplied = false;
        
        static void ApplyCosmetics(object player)
        {
            if (!_unlockCosmetics || _cosmeticsApplied) return;
            try
            {
                var cosmeticType = FindType("CosmeticManager") ?? FindType("CosmeticUnlockManager");
                if (cosmeticType == null) return;
                
                var instance = cosmeticType.GetProperty("Instance",
                    BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
                if (instance == null)
                {
                    instance = cosmeticType.GetField("_instance",
                        BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);
                }
                if (instance == null) return;
                
                var unlockMethod = cosmeticType.GetMethod("UnlockAll",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                unlockMethod?.Invoke(instance, null);
                
                _cosmeticsApplied = true;
            }
            catch { }
        }

        // ===== 冻结计时 =====
        static bool _freezeTimer = false;
        
        static void ApplyFreezeTimer()
        {
            if (!_freezeTimer) return;
            try
            {
                var timerType = FindType("GameTimer") ?? FindType("Timer");
                if (timerType == null) return;
                
                var timeScaleProp = timerType.GetProperty("TimeScale",
                    BindingFlags.Public | BindingFlags.Static);
                if (timeScaleProp != null)
                {
                    timeScaleProp.SetValue(null, 0f);
                }
                
                var setSpeedMethod = timerType.GetMethod("SetSpeed",
                    BindingFlags.Public | BindingFlags.Static);
                setSpeedMethod?.Invoke(null, new object[] { 0f });
            }
            catch { }
        }

        // ===== 穿墙模式 =====
        static bool _wallhack = false;
        
        static void ApplyWallhack(object player)
        {
            try
            {
                var colliderType = player.GetType().GetField("CollisionLayer",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                if (colliderType == null)
                {
                    colliderType = player.GetType().GetField("_collisionLayer",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                }
                if (colliderType != null)
                {
                    colliderType.SetValue(player, _wallhack ? 0u : _originalCollisionLayer);
                }
                
                if (_wallhack && _originalCollisionLayer == 0)
                {
                    _originalCollisionLayer = (uint)colliderType.GetValue(player);
                }
            }
            catch { }
        }
        static uint _originalCollisionLayer = 0;

        // ===== 道具生成 =====
        static bool _itemSpawner = false;
        static List<string> _itemList = new List<string>();
        static int _selectedItem = 0;
        
        static void InitItemList()
        {
            // 从反射中自动收集道具类型
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var t in asm.GetTypes())
                {
                    if (t.Name.StartsWith("Item") && !t.IsAbstract)
                    {
                        _itemList.Add(t.Name);
                    }
                }
            }
        }
        
        static void HandleItemKeys()
        {
            if (!_itemSpawner) return;
            if (IsKeyDown(0x26)) { _selectedItem = Math.Max(0, _selectedItem - 1); Thread.Sleep(100); } // UP
            if (IsKeyDown(0x28)) { _selectedItem = Math.Min(_itemList.Count - 1, _selectedItem + 1); Thread.Sleep(100); } // DOWN
            if (IsKeyDown(0x0D)) { SpawnItem(_selectedItem); Thread.Sleep(500); } // ENTER
        }
        
        static void SpawnItem(int index)
        {
            if (index < 0 || index >= _itemList.Count) return;
            var itemName = _itemList[index];
            try
            {
                var player = _localPlayerProp?.GetValue(null);
                if (player == null) return;
                
                var invProp = player.GetType().GetProperty("InventoryComponent",
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                var inv = invProp?.GetValue(player);
                if (inv == null) return;
                
                var itemType = FindType(itemName);
                if (itemType == null) return;
                
                var item = Activator.CreateInstance(itemType);
                var giveMethod = inv.GetType().GetMethod("GiveItem",
                    BindingFlags.Public | BindingFlags.Instance);
                giveMethod?.Invoke(inv, new[] { item });
                
                Console.WriteLine("[NeoForge] 生成: " + itemName);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[NeoForge] 生成失败: " + ex.Message);
            }
        }
        
        // ===== 辅助方法 =====
        static void LogToggle(string name, bool state)
        {
            Console.WriteLine("[NeoForge] " + name + ": " + (state ? "ON" : "OFF"));
        }
        
        static Type FindType(string name)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                foreach (var t in asm.GetTypes())
                    if (t.Name == name || t.FullName?.EndsWith("." + name) == true)
                        return t;
            return null;
        }
        
        // ===== 控制台菜单 (每30帧) =====
        static void RenderMenu()
        {
            if (!_menuVisible) return;
            
            Console.WriteLine();
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine("|     NeoForge 修改器 v1.0    |");
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine("║ F2 上帝模式        [" + (_godMode ? "开" : "关") + "] ║");
            Console.WriteLine("║ F3 超级跳跃        [" + (_superJump ? "开" : "关") + "] ║");
            Console.WriteLine("║ F4 零重力          [" + (_zeroGravity ? "开" : "关") + "] ║");
            Console.WriteLine("║ F5 三倍速          [" + (_tripleSpeed ? "开" : "关") + "] ║");
            Console.WriteLine("║ F6 解锁外观        [" + (_unlockCosmetics ? "开" : "关") + "] ║");
            Console.WriteLine("║ F7 冻结计时        [" + (_freezeTimer ? "开" : "关") + "] ║");
            Console.WriteLine("║ F8 穿墙模式        [" + (_wallhack ? "开" : "关") + "] ║");
            Console.WriteLine("║ F9 道具生成        [" + (_itemSpawner ? "开" : "关") + "] ║");
            Console.WriteLine("+----------------------------------+");
            Console.WriteLine("| F1 = 菜单  |  END = 退出       |");
            Console.WriteLine("+----------------------------------+");
        }
    }
}