using System;
using System.IO;
using dnlib.DotNet;
using dnlib.DotNet.Emit;

class Program
{
    static void Main(string[] args)
    {
        string gameDllPath = @"D:\Steam\steamapps\common\Pratfall\data_Pratfall_windows_x86_64\Pratfall.dll";
        string backupPath = gameDllPath + ".bak";
        string logPath = @"D:\Steam\steamapps\common\Pratfall\data_Pratfall_windows_x86_64\mod_loader.log";

        Console.WriteLine("=== Pratfall Mod Loader Injector v4 ===");

        // 备份原始 DLL
        if (!File.Exists(backupPath))
        {
            File.Copy(gameDllPath, backupPath);
            Console.WriteLine("Backup created");
        }
        else
        {
            File.Copy(backupPath, gameDllPath, true);
            Console.WriteLine("Restored from backup");
        }

        // 加载游戏 DLL
        var module = ModuleDefMD.Load(gameDllPath);
        Console.WriteLine($"Loaded: {module.Name}");

        // 查找 GameEntry
        TypeDef? gameEntryType = null;
        foreach (var type in module.GetTypes())
        {
            if (type.Name == "GameEntry" && type.Namespace == "")
            {
                gameEntryType = type;
                break;
            }
        }

        if (gameEntryType == null) { Console.WriteLine("ERROR: GameEntry not found"); return; }

        // 查找 OnGameSetupCompleted 方法 (游戏完全初始化后调用)
        MethodDef? setupCompletedMethod = null;
        foreach (var method in gameEntryType.Methods)
        {
            if (method.Name == "OnGameSetupCompleted")
            {
                setupCompletedMethod = method;
                break;
            }
        }

        if (setupCompletedMethod == null) { Console.WriteLine("ERROR: OnGameSetupCompleted not found"); return; }

        Console.WriteLine($"Found: GameEntry.OnGameSetupCompleted()");

        // 在 GameEntry 中添加一个静态方法来加载 Mod
        var loadModsMethod = new MethodDefUser("LoadMods",
            MethodSig.CreateStatic(module.CorLibTypes.Void),
            dnlib.DotNet.MethodImplAttributes.IL | dnlib.DotNet.MethodImplAttributes.Managed,
            dnlib.DotNet.MethodAttributes.Public | dnlib.DotNet.MethodAttributes.Static | dnlib.DotNet.MethodAttributes.HideBySig);

        gameEntryType.Methods.Add(loadModsMethod);

        // 创建方法体
        var body = new CilBody();
        loadModsMethod.Body = body;

        // 获取方法引用
        var appendAllTextMethod = module.Import(
            typeof(File).GetMethod("AppendAllText", new Type[] { typeof(string), typeof(string) }));
        var loadFromMethod = module.Import(
            typeof(System.Reflection.Assembly).GetMethod("LoadFrom", new Type[] { typeof(string) }));
        var getTypeFromAsmMethod = module.Import(
            typeof(System.Reflection.Assembly).GetMethod("GetType", new Type[] { typeof(string) }));
        var getTypeMethod = module.Import(
            typeof(Type).GetMethod("GetMethod", new Type[] { typeof(string) }));
        var invokeMethod = module.Import(
            typeof(System.Reflection.MethodInfo).GetMethod("Invoke", new Type[] { typeof(object), typeof(object[]) }));

        // 生成 IL 代码
        body.Instructions.Add(OpCodes.Ldstr.ToInstruction(logPath));
        body.Instructions.Add(OpCodes.Ldstr.ToInstruction("[LoadMods] Called!\n"));
        body.Instructions.Add(OpCodes.Call.ToInstruction(appendAllTextMethod));

        string modDllPath = @"D:\Steam\steamapps\common\Pratfall\data_Pratfall_windows_x86_64\PratfallItemSpawner.dll";
        body.Instructions.Add(OpCodes.Ldstr.ToInstruction(modDllPath));
        body.Instructions.Add(OpCodes.Call.ToInstruction(loadFromMethod));

        body.Instructions.Add(OpCodes.Ldstr.ToInstruction("PratfallItemSpawner.ModEntry"));
        body.Instructions.Add(OpCodes.Callvirt.ToInstruction(getTypeFromAsmMethod));

        body.Instructions.Add(OpCodes.Ldstr.ToInstruction("Load"));
        body.Instructions.Add(OpCodes.Callvirt.ToInstruction(getTypeMethod));

        body.Instructions.Add(OpCodes.Ldnull.ToInstruction());
        body.Instructions.Add(OpCodes.Ldnull.ToInstruction());
        body.Instructions.Add(OpCodes.Callvirt.ToInstruction(invokeMethod));
        body.Instructions.Add(OpCodes.Pop.ToInstruction());

        body.Instructions.Add(OpCodes.Ldstr.ToInstruction(logPath));
        body.Instructions.Add(OpCodes.Ldstr.ToInstruction("[LoadMods] Completed!\n"));
        body.Instructions.Add(OpCodes.Call.ToInstruction(appendAllTextMethod));

        body.Instructions.Add(OpCodes.Ret.ToInstruction());

        Console.WriteLine("Created LoadMods() method");

        // 在 OnGameSetupCompleted 方法开头调用 LoadMods()
        if (setupCompletedMethod.Body == null)
            setupCompletedMethod.Body = new CilBody();

        setupCompletedMethod.Body.Instructions.Insert(0, OpCodes.Call.ToInstruction(loadModsMethod));

        Console.WriteLine("Injected call to LoadMods() at start of OnGameSetupCompleted()");

        // 保存
        string tempPath = gameDllPath + ".tmp";
        module.Write(tempPath);
        File.Delete(gameDllPath);
        File.Move(tempPath, gameDllPath);

        Console.WriteLine("DLL patched successfully!");
        Console.WriteLine("Now start the game - mods will load AFTER game initialization!");
    }
}
