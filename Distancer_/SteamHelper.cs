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
            return $"cmd /c start \"\" \"{exePath}\" --with-game && %command%";
        }

        /// <summary>
        /// Searches local Steam libraries for Wardogs' AppID and opens Steam Game Properties if found.
        /// Returns true if the game properties URI was launched.
        /// </summary>
        public static bool TryOpenWardogsLaunchOptions()
        {
            try
            {
                string? steamPath = GetSteamPath();
                if (string.IsNullOrWhiteSpace(steamPath) || !Directory.Exists(steamPath))
                    return false;

                string? appId = FindWardogsAppId(steamPath!);
                if (!string.IsNullOrEmpty(appId))
                {
                    Process.Start(new ProcessStartInfo($"steam://gameproperties/{appId}")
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
