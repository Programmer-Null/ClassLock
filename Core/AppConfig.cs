using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ClassLock
{
    public static class AppConfig
    {
        public static int TopMostInterval = 3000;
        public static int NetworkInterval = 2000;
        public static int WallpaperFrameMs = 160;
        public static bool BlockWinKey = true;
        public static bool BlockAltTab = true;
        public static bool BlockAltF4 = true;
        public static bool BlockPrintScreen = true;
        public static int AlertPort = 8888;
        public static int ChatPort = 8889;

        public static string ConfigPath
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClassLock");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return Path.Combine(dir, "config.ini");
            }
        }

        public static void Load()
        {
            try
            {
                if (!File.Exists(ConfigPath)) return;
                string[] lines = File.ReadAllLines(ConfigPath);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
                    int idx = line.IndexOf('=');
                    if (idx <= 0) continue;

                    string key = line.Substring(0, idx).Trim();
                    string val = line.Substring(idx + 1).Trim();

                    int iv;
                    bool bv;

                    switch (key)
                    {
                        case "TopMostInterval":
                            if (int.TryParse(val, out iv) && iv >= 300) TopMostInterval = iv;
                            break;
                        case "NetworkInterval":
                            if (int.TryParse(val, out iv) && iv >= 300) NetworkInterval = iv;
                            break;
                        case "WallpaperFrameMs":
                            if (int.TryParse(val, out iv) && iv >= 20) WallpaperFrameMs = iv;
                            break;
                        case "BlockWinKey":
                            if (bool.TryParse(val, out bv)) BlockWinKey = bv;
                            break;
                        case "BlockAltTab":
                            if (bool.TryParse(val, out bv)) BlockAltTab = bv;
                            break;
                        case "BlockAltF4":
                            if (bool.TryParse(val, out bv)) BlockAltF4 = bv;
                            break;
                        case "BlockPrintScreen":
                            if (bool.TryParse(val, out bv)) BlockPrintScreen = bv;
                            break;
                        case "AlertPort":
                            if (int.TryParse(val, out iv) && iv >= 1 && iv <= 65535) AlertPort = iv;
                            break;
                        case "ChatPort":
                            if (int.TryParse(val, out iv) && iv >= 1 && iv <= 65535) ChatPort = iv;
                            break;
                    }
                }
            }
            catch { /* 静默失败，使用默认值 */ }
        }

        public static void Save()
        {
            try
            {
                var lines = new List<string>();
                lines.Add("# ClassLock 配置文件");
                lines.Add("TopMostInterval=" + TopMostInterval.ToString(CultureInfo.InvariantCulture));
                lines.Add("NetworkInterval=" + NetworkInterval.ToString(CultureInfo.InvariantCulture));
                lines.Add("WallpaperFrameMs=" + WallpaperFrameMs.ToString(CultureInfo.InvariantCulture));
                lines.Add("BlockWinKey=" + BlockWinKey.ToString());
                lines.Add("BlockAltTab=" + BlockAltTab.ToString());
                lines.Add("BlockAltF4=" + BlockAltF4.ToString());
                lines.Add("BlockPrintScreen=" + BlockPrintScreen.ToString());
                lines.Add("AlertPort=" + AlertPort.ToString(CultureInfo.InvariantCulture));
                lines.Add("ChatPort=" + ChatPort.ToString(CultureInfo.InvariantCulture));
                File.WriteAllLines(ConfigPath, lines.ToArray());
            }
            catch { }
        }

        public static void Reset()
        {
            TopMostInterval = 3000;
            NetworkInterval = 2000;
            WallpaperFrameMs = 160;
            BlockWinKey = true;
            BlockAltTab = true;
            BlockAltF4 = true;
            BlockPrintScreen = true;
            AlertPort = 8888;
            ChatPort = 8889;
        }
    }
}