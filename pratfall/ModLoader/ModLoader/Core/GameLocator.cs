namespace PratfallModLoader.Core;

/// <summary>
/// 自动查找 Pratfall 游戏安装目录
/// </summary>
public static class GameLocator
{
    /// <summary>
    /// 查找游戏目录，优先级：环境变量 > 常见路径 > Steam 库
    /// </summary>
    public static string? FindGameDirectory()
    {
        // 1. 环境变量
        string? envDir = Environment.GetEnvironmentVariable("PRATFALL_DIR");
        if (!string.IsNullOrEmpty(envDir) && Directory.Exists(envDir) && File.Exists(Path.Combine(envDir, "Pratfall.exe")))
        {
            Console.WriteLine($"[GameLocator] Found via env: {envDir}");
            return envDir;
        }

        // 2. 常见 Steam 路径
        string[] commonPaths = {
            @"D:\Steam\steamapps\common\Pratfall",
            @"C:\Program Files (x86)\Steam\steamapps\common\Pratfall",
            @"C:\Program Files\Steam\steamapps\common\Pratfall",
        };

        foreach (var path in commonPaths)
        {
            if (Directory.Exists(path) && File.Exists(Path.Combine(path, "Pratfall.exe")))
            {
                Console.WriteLine($"[GameLocator] Found at: {path}");
                return path;
            }
        }

        // 3. 搜索 Steam 库文件
        string? steamDir = FindSteamDirectory();
        if (steamDir != null)
        {
            string libraryFolders = Path.Combine(steamDir, "steamapps", "libraryfolders.vdf");
            if (File.Exists(libraryFolders))
            {
                var dirs = ParseSteamLibraryFolders(libraryFolders);
                foreach (var dir in dirs)
                {
                    string candidate = Path.Combine(dir, "steamapps", "common", "Pratfall");
                    if (Directory.Exists(candidate) && File.Exists(Path.Combine(candidate, "Pratfall.exe")))
                    {
                        Console.WriteLine($"[GameLocator] Found via Steam library: {candidate}");
                        return candidate;
                    }
                }
            }
        }

        // 4. 当前目录
        if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), "Pratfall.exe")))
        {
            Console.WriteLine("[GameLocator] Found in current directory");
            return Directory.GetCurrentDirectory();
        }

        return null;
    }

    private static string? FindSteamDirectory()
    {
        // Windows 注册表
        try
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam");
            string? installPath = key?.GetValue("InstallPath") as string;
            if (!string.IsNullOrEmpty(installPath) && Directory.Exists(installPath))
                return installPath;
        }
        catch { }

        // 常见路径
        string[] steamPaths = {
            @"D:\Steam",
            @"C:\Program Files (x86)\Steam",
            @"C:\Program Files\Steam",
        };
        return steamPaths.FirstOrDefault(Directory.Exists);
    }

    private static List<string> ParseSteamLibraryFolders(string vdfPath)
    {
        var dirs = new List<string>();
        try
        {
            string content = File.ReadAllText(vdfPath);
            // 简单解析 "path"		"D:\\Steam"
            var lines = content.Split('\n');
            foreach (var line in lines)
            {
                if (line.Contains("\"path\""))
                {
                    int start = line.IndexOf('"', line.IndexOf("\"path\"") + 5);
                    if (start < 0) continue;
                    int end = line.IndexOf('"', start + 1);
                    if (end < 0) continue;
                    string path = line.Substring(start + 1, end - start - 1).Replace("\\\\", "\\");
                    if (Directory.Exists(path))
                        dirs.Add(path);
                }
            }
        }
        catch { }
        return dirs;
    }
}
