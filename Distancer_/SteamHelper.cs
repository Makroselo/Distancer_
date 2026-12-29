using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Distancer_
{
    internal static class SteamHelper
    {
        private const uint TH32CS_SNAPPROCESS = 0x00000002;
        private static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);
        private static readonly int SelfPid = GetCurrentPid();
        private static string? cachedWardogsAppId;
        private static readonly Regex AppsBlockRegex = new Regex("\"apps\"\\s*\\{", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex LaunchOptionsRegex = new Regex("\"LaunchOptions\"\\s+\"((?:\\\\.|[^\"])*)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex LibraryPathRegex = new Regex("\"path\"\\s+\"([^\"]+)\"", RegexOptions.Compiled);
        private static readonly Regex AcfNameRegex = new Regex("\"name\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex AcfAppIdRegex = new Regex("\"appid\"\\s+\"(\\d+)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct PROCESSENTRY32W
        {
            public uint dwSize;
            public uint cntUsage;
            public uint th32ProcessID;
            public IntPtr th32DefaultHeapID;
            public uint th32ModuleID;
            public uint cntThreads;
            public uint th32ParentProcessID;
            public int pcPriClassBase;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szExeFile;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateToolhelp32Snapshot(uint dwFlags, uint th32ProcessID);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool Process32FirstW(IntPtr hSnapshot, ref PROCESSENTRY32W lppe);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool Process32NextW(IntPtr hSnapshot, ref PROCESSENTRY32W lppe);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        private static int GetCurrentPid()
        {
            using Process current = Process.GetCurrentProcess();
            return current.Id;
        }
        public static string BuildLaunchCommand(string exePath)
        {
            return $"\"{exePath}\" --with-game %command%";
        }

        public static bool HasMismatchedWardogsLaunchPath(string currentExePath, out string? configuredExePath)
        {
            configuredExePath = null;
            if (!TryGetWardogsLaunchExePath(out string? foundPath) || string.IsNullOrEmpty(foundPath))
                return false;

            string normalizedCurrent = Path.GetFullPath(currentExePath);
            if (!string.Equals(foundPath, normalizedCurrent, StringComparison.OrdinalIgnoreCase))
            {
                configuredExePath = foundPath;
                return true;
            }

            return false;
        }

        public static bool IsWardogsConfiguredForPath(string targetExePath)
        {
            if (!TryGetWardogsLaunchExePath(out string? foundPath) || string.IsNullOrEmpty(foundPath))
                return false;

            try
            {
                string normalizedTarget = Path.GetFullPath(targetExePath);
                return string.Equals(foundPath, normalizedTarget, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static bool TryGetWardogsLaunchExePath(out string? configuredExePath)
        {
            configuredExePath = null;
            try
            {
                string? steamPath = GetSteamPath();
                if (string.IsNullOrWhiteSpace(steamPath) || !Directory.Exists(steamPath))
                    return false;

                string? appId = FindWardogsAppId(steamPath!);
                if (string.IsNullOrEmpty(appId))
                    return false;

                string userDataDir = Path.Combine(steamPath!, "userdata");
                if (!Directory.Exists(userDataDir))
                    return false;

                foreach (string userDir in Directory.EnumerateDirectories(userDataDir))
                {
                    string localConfigPath = Path.Combine(userDir, "config", "localconfig.vdf");
                    if (!File.Exists(localConfigPath))
                        continue;

                    string content = File.ReadAllText(localConfigPath);
                    string? launchOptions = ExtractAppLaunchOptions(content, appId!);
                    if (string.IsNullOrWhiteSpace(launchOptions))
                        continue;

                    if (launchOptions!.IndexOf("--with-game", StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    Match exeMatch = Regex.Match(
                        launchOptions,
                        "(?:\"([^\"]+\\.exe)\"|(\\S+\\.exe))\\s+--with-game",
                        RegexOptions.IgnoreCase);

                    if (!exeMatch.Success)
                        continue;

                    string rawExe = exeMatch.Groups[1].Success ? exeMatch.Groups[1].Value : exeMatch.Groups[2].Value;
                    try
                    {
                        configuredExePath = Path.GetFullPath(rawExe);
                    }
                    catch
                    {
                        configuredExePath = rawExe;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }

            return false;
        }

        private static string? ExtractAppLaunchOptions(string vdfContent, string appId)
        {
            Match appsMatch = AppsBlockRegex.Match(vdfContent);
            if (!appsMatch.Success)
                return null;

            int appsStart = appsMatch.Index + appsMatch.Length;
            int appsEnd = FindMatchingBrace(vdfContent, appsStart - 1);
            if (appsEnd <= appsStart)
                return null;

            string appsBlock = vdfContent.Substring(appsStart, appsEnd - appsStart);
            Match appMatch = Regex.Match(appsBlock, $"\"{Regex.Escape(appId)}\"\\s*\\{{");
            if (!appMatch.Success)
                return null;

            int appStart = appMatch.Index + appMatch.Length;
            int appEnd = FindMatchingBrace(appsBlock, appStart - 1);
            if (appEnd <= appStart)
                return null;

            string appBlock = appsBlock.Substring(appStart, appEnd - appStart);
            Match optMatch = LaunchOptionsRegex.Match(appBlock);
            if (!optMatch.Success)
                return null;

            return optMatch.Groups[1].Value
                .Replace("\\\\", "\\")
                .Replace("\\\"", "\"");
        }

        private static int FindMatchingBrace(string text, int openBraceIndex)
        {
            int depth = 0;
            bool inQuotes = false;
            for (int i = openBraceIndex; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '"' && (i == 0 || text[i - 1] != '\\'))
                {
                    inQuotes = !inQuotes;
                }
                else if (!inQuotes)
                {
                    if (c == '{')
                        depth++;
                    else if (c == '}')
                    {
                        depth--;
                        if (depth == 0)
                            return i;
                    }
                }
            }
            return -1;
        }

        /// <summary>
        /// Searches local Steam libraries for Wardogs' AppID and opens Steam Game Properties if found.
        /// Returns true if the game properties URI was launched.
        /// </summary>
        public static bool TryOpenWardogsLaunchOptions() => TryOpenWardogsSteamUri("steam://gameproperties/{0}");

        public static void BringFormToFront(Form form)
        {
            if (form == null || form.IsDisposed)
                return;

            try
            {
                if (!form.Visible)
                    form.Show();

                if (form.WindowState == FormWindowState.Minimized)
                    form.WindowState = FormWindowState.Normal;

                bool prevTopMost = form.TopMost;
                form.TopMost = true;
                form.Activate();
                form.TopMost = prevTopMost;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        /// <summary>
        /// Opens Wardogs' Steam Library details page (Play button view) if found.
        /// </summary>
        public static bool OpenWardogsInLibrary() => TryOpenWardogsSteamUri("steam://nav/games/details/{0}");

        private static bool TryOpenWardogsSteamUri(string uriFormat)
        {
            try
            {
                string? steamPath = GetSteamPath();
                if (string.IsNullOrWhiteSpace(steamPath) || !Directory.Exists(steamPath))
                    return false;

                string? appId = FindWardogsAppId(steamPath!);
                if (!string.IsNullOrEmpty(appId))
                {
                    Process.Start(new ProcessStartInfo(string.Format(uriFormat, appId))
                    {
                        UseShellExecute = true
                    });
                    return true;
                }

                // Fallback: open Steam games view
                Process.Start(new ProcessStartInfo("steam://open/games")
                {
                    UseShellExecute = true
                });
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return false;
            }
        }

        public static bool IsWardogsRunning()
        {
            IntPtr snapshot = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
            if (snapshot == IntPtr.Zero || snapshot == INVALID_HANDLE_VALUE)
                return false;

            try
            {
                var entry = new PROCESSENTRY32W
                {
                    dwSize = (uint)Marshal.SizeOf(typeof(PROCESSENTRY32W))
                };

                if (!Process32FirstW(snapshot, ref entry))
                    return false;

                do
                {
                    if ((int)entry.th32ProcessID != SelfPid &&
                        !string.IsNullOrEmpty(entry.szExeFile) &&
                        entry.szExeFile.IndexOf("wardogs", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }
                while (Process32NextW(snapshot, ref entry));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
            finally
            {
                CloseHandle(snapshot);
            }

            return false;
        }

        private static string? GetSteamPath()
        {
            using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam"))
            {
                if (key?.GetValue("SteamPath") is string p && !string.IsNullOrWhiteSpace(p))
                    return p.Replace('/', '\\');
            }

            using (RegistryKey? key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam"))
            {
                if (key?.GetValue("InstallPath") is string p && !string.IsNullOrWhiteSpace(p))
                    return p;
            }

            return null;
        }

        private static string? FindWardogsAppId(string steamPath)
        {
            if (!string.IsNullOrEmpty(cachedWardogsAppId))
                return cachedWardogsAppId;

            var libraryFolders = new List<string> { steamPath };
            string libraryVdf = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");

            if (File.Exists(libraryVdf))
            {
                string content = File.ReadAllText(libraryVdf);
                foreach (Match m in LibraryPathRegex.Matches(content))
                {
                    string folder = m.Groups[1].Value.Replace(@"\\", @"\");
                    if (Directory.Exists(folder) && !libraryFolders.Contains(folder))
                        libraryFolders.Add(folder);
                }
            }

            foreach (string folder in libraryFolders)
            {
                string steamApps = Path.Combine(folder, "steamapps");
                if (!Directory.Exists(steamApps))
                    continue;

                foreach (string acf in Directory.EnumerateFiles(steamApps, "appmanifest_*.acf"))
                {
                    try
                    {
                        string text = File.ReadAllText(acf);
                        Match nameMatch = AcfNameRegex.Match(text);
                        if (!nameMatch.Success)
                            continue;

                        if (nameMatch.Groups[1].Value.IndexOf("wardogs", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            Match idMatch = AcfAppIdRegex.Match(text);
                            if (idMatch.Success)
                            {
                                cachedWardogsAppId = idMatch.Groups[1].Value;
                                return cachedWardogsAppId;
                            }
                        }
                    }
                    catch
                    {
                        // Ignore unreadable manifest
                    }
                }
            }

            return null;
        }
    }
}
