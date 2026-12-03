using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace Distancer_
{
    internal static class SteamHelper
    {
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
            Match appsMatch = Regex.Match(vdfContent, "\"apps\"\\s*\\{", RegexOptions.IgnoreCase);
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
            Match optMatch = Regex.Match(appBlock, "\"LaunchOptions\"\\s+\"((?:\\\\.|[^\"])*)\"", RegexOptions.IgnoreCase);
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
            int selfPid = Process.GetCurrentProcess().Id;
            try
            {
                foreach (Process proc in Process.GetProcesses())
                {
                    try
                    {
                        if (proc.Id == selfPid)
                            continue;

                        if (proc.ProcessName.IndexOf("wardogs", StringComparison.OrdinalIgnoreCase) >= 0)
                            return true;
                    }
                    catch
                    {
                        // Ignore inaccessible system processes
                    }
                    finally
                    {
                        proc.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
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
            var libraryFolders = new List<string> { steamPath };
            string libraryVdf = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");

            if (File.Exists(libraryVdf))
            {
                string content = File.ReadAllText(libraryVdf);
                foreach (Match m in Regex.Matches(content, "\"path\"\\s+\"([^\"]+)\""))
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
                        Match nameMatch = Regex.Match(text, "\"name\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase);
                        if (!nameMatch.Success)
                            continue;

                        if (nameMatch.Groups[1].Value.IndexOf("wardogs", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            Match idMatch = Regex.Match(text, "\"appid\"\\s+\"(\\d+)\"", RegexOptions.IgnoreCase);
                            if (idMatch.Success)
                                return idMatch.Groups[1].Value;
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
