using System;
using System.IO;

namespace TestHook
{
    public static class Hook
    {
        public static void Initialize()
        {
            // 立即写入文件，不依赖任何其他东西
            try
            {
                File.WriteAllText(@"D:\Steam\steamapps\common\Pratfall\test_hook.txt",
                    $"Hook ran at {DateTime.Now}\nProcess: {System.Diagnostics.Process.GetCurrentProcess().ProcessName}\n");
            }
            catch { }
        }
    }
}
