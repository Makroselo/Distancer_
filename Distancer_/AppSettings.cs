using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Globalization;

namespace Distancer_
{
    internal enum AppLanguage
    {
        En,
        Tr,
        De
    }

    internal sealed class AppSettings
    {
        public const string RegistryKeyPath = @"Software\Distancer_";

        public bool DistancerActive { get; set; } = true;
        public bool F6Standby { get; set; } = false;
        public bool HideWhenStart { get; set; } = false;
        public bool AutoUpdate { get; set; } = true;
        public int AutoClickerCps { get; set; } = 20;
        public bool InstallPromptShown { get; set; } = false;
        public bool SteamLaunchConfigured { get; set; } = false;
        public bool DarkTheme { get; set; } = true;
        public AppLanguage Language { get; set; } = DetectSystemLanguage();

        public static AppSettings Load()
        {
            var settings = new AppSettings();
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath);
                if (key == null)
                    return settings;

                if (key.GetValue("DistancerActive") is int d)
                    settings.DistancerActive = d == 1;

                if (key.GetValue("F6Standby") is int f)
                    settings.F6Standby = f == 1;

                if (key.GetValue("HideWhenStart") is int hs)
                    settings.HideWhenStart = hs == 1;

                if (key.GetValue("AutoUpdate") is int au)
                    settings.AutoUpdate = au == 1;

                if (key.GetValue("AutoClickerCps") is int cps)
                    settings.AutoClickerCps = NormalizeCps(cps);

                if (key.GetValue("InstallPromptShown") is int ip)
                    settings.InstallPromptShown = ip == 1;

                if (key.GetValue("SteamLaunchConfigured") is int slc)
                    settings.SteamLaunchConfigured = slc == 1;

                if (key.GetValue("DarkTheme") is int dt)
                    settings.DarkTheme = dt == 1;

                if (key.GetValue("Language") is string lang)
                    settings.Language = ParseLanguage(lang);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }

            return settings;
        }

        public void Save()
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.CreateSubKey(RegistryKeyPath);
                if (key == null)
                    return;

                key.SetValue("DistancerActive", DistancerActive ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("F6Standby", F6Standby ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("HideWhenStart", HideWhenStart ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("AutoUpdate", AutoUpdate ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("AutoClickerCps", NormalizeCps(AutoClickerCps), RegistryValueKind.DWord);
                key.SetValue("InstallPromptShown", InstallPromptShown ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("SteamLaunchConfigured", SteamLaunchConfigured ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("DarkTheme", DarkTheme ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("Language", LanguageToCode(Language), RegistryValueKind.String);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        public static int NormalizeCps(int cps, int maxCps = 200)
        {
            int clamped = Math.Max(5, Math.Min(maxCps, cps));
            return (int)Math.Round(clamped / 5.0) * 5;
        }

        public static AppLanguage DetectSystemLanguage()
        {
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant() switch
            {
                "tr" => AppLanguage.Tr,
                "de" => AppLanguage.De,
                _ => AppLanguage.En
            };
        }

        public static AppLanguage ParseLanguage(string? code)
        {
            return (code ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "tr" => AppLanguage.Tr,
                "de" => AppLanguage.De,
                _ => AppLanguage.En
            };
        }

        public static string LanguageToCode(AppLanguage language)
        {
            return language switch
            {
                AppLanguage.Tr => "tr",
                AppLanguage.De => "de",
                _ => "en"
            };
        }
    }

    internal static class Strings
    {
        public static string Pick(AppLanguage lang, string en, string tr, string de) => lang switch
        {
            AppLanguage.Tr => tr,
            AppLanguage.De => de,
            _ => en
        };

        public static string F6Title(AppLanguage l) => "F6 - AutoClicker";
        public static string F7Title(AppLanguage l) => Pick(l, "F7 - Mortar Coordinates", "F7 - Havan Koordinatı", "F7 - Mörser-Koordinaten");
        public static string F8Title(AppLanguage l) => Pick(l, "F8 - Target Coordinates", "F8 - Hedef Koordinatı", "F8 - Ziel-Koordinaten");
        public static string DistanceTitle(AppLanguage l) => Pick(l, "Calculated Distance", "Hesaplanan Mesafe", "Berechnete Distanz");

        public static string BtnActive(AppLanguage l) => Pick(l, "Active", "Aktif", "Aktiv");
        public static string BtnInactive(AppLanguage l) => Pick(l, "Inactive", "Pasif", "Inaktiv");
        public static string BtnStandby(AppLanguage l) => Pick(l, "Standby", "Beklemede", "Bereit");
        public static string BtnDisabled(AppLanguage l) => Pick(l, "Disabled", "Devre Dışı", "Deaktiviert");

        public static string StatusWaiting(AppLanguage l) => Pick(l, "Waiting", "Bekleniyor", "Wartet");
        public static string StatusDisabled(AppLanguage l) => Pick(l, "Disabled", "Devre Dışı", "Deaktiviert");
        public static string StatusCaptured(AppLanguage l) => Pick(l, "Captured", "Alındı", "Erfasst");
        public static string StatusNoCopy(AppLanguage l) => Pick(l, "No Copy", "Kopyalanmadı", "Nicht kopiert");
        public static string StatusInvalid(AppLanguage l) => Pick(l, "Invalid Format", "Geçersiz Format", "Ungültiges Format");
        public static string StatusError(AppLanguage l) => Pick(l, "Error", "Hata", "Fehler");

        public static string HotkeyErrorTitle(AppLanguage l) => Pick(l, "Hotkey Error", "Kısayol Hatası", "Hotkey-Fehler");
        public static string HotkeyF6Error(AppLanguage l) => Pick(l,
            "Could not register F6.\nAnother application may be using this key.",
            "F6 tuşu kaydedilemedi.\nBaşka bir uygulama bu tuşu kullanıyor olabilir.",
            "F6 konnte nicht registriert werden.\nEine andere Anwendung verwendet möglicherweise diese Taste.");
        public static string HotkeyF7F8Error(AppLanguage l) => Pick(l,
            "Could not register F7/F8.\nAnother application may be using these keys.",
            "F7/F8 tuşları kaydedilemedi.\nBaşka bir uygulama bu tuşları kullanıyor olabilir.",
            "F7/F8 konnten nicht registriert werden.\nEine andere Anwendung verwendet möglicherweise diese Tasten.");

        public static string TrayShow(AppLanguage l) => Pick(l, "Show", "Göster", "Anzeigen");
        public static string TrayF6(AppLanguage l) => "F6 AutoClicker";
        public static string TrayF7F8(AppLanguage l) => "F7/F8 Distancer";
        public static string TrayClose(AppLanguage l) => Pick(l, "Close", "Kapat", "Beenden");

        public static string TabMain(AppLanguage l) => Pick(l, "Lobby", "Lobi", "Lobby");
        public static string TabSettings(AppLanguage l) => Pick(l, "Settings", "Ayarlar", "Optionen");
        public static string TabHelp(AppLanguage l) => Pick(l, "Help", "Yardım", "Hilfe");
        public static string CopyOpenSteam(AppLanguage l) => Pick(l,
            "Auto-launch with Wardogs (Steam)",
            "Wardogs ile otomatik başlat (Steam)",
            "Mit Wardogs starten (Steam)");
        public static string CopyOpenSteamTooltip(AppLanguage l) => Pick(l,
            "Distancer+ launches automatically with Wardogs and closes when the game exits.",
            "Wardogs açıldığında Distancer+ otomatik başlar, oyun kapanınca kapanır.",
            "Distancer+ startet automatisch mit Wardogs und schließt sich beim Beenden des Spiels.");
        public static string SteamHint(AppLanguage l) => Pick(l,
            "Copies launch command → Paste into the opened tab",
            "Komutu kopyalar → Açılan sekmeye yapıştır",
            "Kopiert Startbefehl → Im geöffneten Tab einfügen");
        public static string SteamCopiedFound(AppLanguage l) => Pick(l,
            "Copied! Paste into: General → Launch Options (at the bottom)",
            "Kopyalandı! Yapıştır: Genel → Başlatma Seçenekleri (en altta)",
            "Kopiert! Einfügen unter: Allgemein → Startoptionen (unten)");
        public static string SteamCopiedNotFound(AppLanguage l) => Pick(l,
            "Copied! Open Steam > Wardogs > Properties > General > Launch Options",
            "Kopyalandı! Steam > Wardogs > Özellikler > Genel > Başlatma Seçenekleri",
            "Kopiert! Steam > Wardogs > Eigenschaften > Allgemein > Startoptionen");
        public static string HideWhenStart(AppLanguage l) => Pick(l, "Hide when start", "Başlangıçta gizle", "Beim Start ausblenden");
        public static string AutoUpdate(AppLanguage l) => Pick(l, "Auto update", "Otomatik güncelle", "Auto-Update");
        public static string CpsNormalTooltip(AppLanguage l) => Pick(l,
            "Default: 20 CPS (recommended max: 30 CPS)",
            "Varsayılan: 20 CPS (önerilen üst sınır: 30 CPS)",
            "Standard: 20 CPS (empfohlenes Maximum: 30 CPS)");
        public static string CpsHighWarningTooltip(AppLanguage l) => Pick(l,
            "High CPS (over 30) may cause some games to miss clicks.",
            "Yüksek CPS (30 üstü) bazı oyunlarda tıklamaların algılanmamasına yol açabilir.",
            "Hohe CPS (über 30) können dazu führen, dass manche Spiele Klicks nicht erkennen.");
        public static string CpsDangerTooltip(AppLanguage l) => Pick(l,
            "Extreme CPS! Games may drop clicks or behave unexpectedly. Use at your own risk.",
            "Aşırı CPS! Oyunlar tıklamaları kaçırabilir veya kararsız davranabilir. Sorumluluk sende.",
            "Extreme CPS! Spiele können Klicks verwerfen. Nutzung auf eigene Gefahr.");
        public static string CpsMoreOff(AppLanguage l) => Pick(l, "More?", "Daha?", "Mehr?");
        public static string CpsMoreOn(AppLanguage l) => Pick(l, "MORE!", "DAHA!", "MEHR!");
        public static string CpsMoreTooltip(AppLanguage l) => Pick(l,
            "Unlock 5–80 CPS overdrive mode (at your own risk).",
            "5–80 CPS sınırını aç (sorumluluk sende).",
            "5–80 CPS Overdrive freischalten (auf eigene Gefahr).");
        public static string CpsPsstOff(AppLanguage l) => "psst";
        public static string CpsPsstOn(AppLanguage l) => "psst!";
        public static string CpsPsstTooltip(AppLanguage l) => Pick(l,
            "Psst... unlock hidden 5–200 CPS void zone.",
            "Psst... gizli 5–200 CPS bölgesini aç.",
            "Psst... versteckte 5–200 CPS Zone öffnen.");
        public static string ThemeLabel(AppLanguage l) => Pick(l, "Theme", "Tema", "Design");
        public static string ThemeDark(AppLanguage l) => Pick(l, "Dark", "Koyu", "Dunkel");
        public static string ThemeLight(AppLanguage l) => Pick(l, "Light", "Açık", "Hell");
        public static string LanguageLabel(AppLanguage l) => Pick(l, "Language", "Dil", "Sprache");

        public static string HelpBody(AppLanguage l) => Pick(l,
            "1. F7 & F8 — Mortar Distance Calculator\n" +
            "   • Open the map in Wardogs, right-click a point and select \"Mark the coordinates\".\n" +
            "   • When the in-game chat opens with coordinates, press F7 (Mortar) or F8 (Target).\n" +
            "   • Once both are captured, the distance is calculated and pasted back into chat automatically.\n" +
            "   • Your previous clipboard content is restored afterward.\n\n" +
            "2. F6 — AutoClicker (5–45 CPS)\n" +
            "   • Enable F6 in the app (Standby), then press F6 anytime in-game to start or stop clicking.\n" +
            "   • You can adjust CPS in Settings (default 20; above 30 may be missed by some games).\n\n" +
            "3. Run with Wardogs\n" +
            "   • Open Settings, click \"Auto-launch with Wardogs (Steam)\", and paste into the opened Launch Options.\n" +
            "   • Distancer+ will start with the game and close automatically when Wardogs exits.",

            "1. F7 & F8 — Havan Mesafe Hesaplayıcı\n" +
            "   • Wardogs'ta haritayı açın, bir noktaya sağ tıklayıp \"Koordinatları işaretle\" (Mark the coordinates) seçin.\n" +
            "   • Oyun içi sohbet koordinatla açıldığında F7 (Havan) veya F8 (Hedef) tuşuna basın.\n" +
            "   • İki koordinat da alındığında mesafe otomatik hesaplanıp sohbete yapıştırılır.\n" +
            "   • Önceki pano içeriğiniz işlem sonunda geri yüklenir.\n\n" +
            "2. F6 — AutoClicker (5–45 CPS)\n" +
            "   • Uygulamadan F6'yı açın (Beklemede); oyun içinde F6'ya basarak başlatıp durdurabilirsiniz.\n" +
            "   • Hızı Ayarlar'dan değiştirebilirsiniz (varsayılan 20; 30 üstü bazı oyunlarda algılanmayabilir).\n\n" +
            "3. Wardogs ile Çalıştır\n" +
            "   • Ayarlar'da \"Wardogs ile otomatik başlat (Steam)\" butonuna tıklayın ve açılan Başlatma Seçenekleri alanına yapıştırın.\n" +
            "   • Distancer+ oyunla birlikte açılır ve Wardogs kapanınca otomatik kapanır.",

            "1. F7 & F8 — Mörser-Distanzrechner\n" +
            "   • Öffne die Karte in Wardogs, rechtsklicke auf einen Punkt und wähle \"Koordinaten markieren\" (Mark the coordinates).\n" +
            "   • Wenn sich der Chat mit den Koordinaten öffnet, drücke F7 (Mörser) oder F8 (Ziel).\n" +
            "   • Sobald beide erfasst sind, wird die Distanz berechnet und automatisch in den Chat eingefügt.\n" +
            "   • Deine vorherige Zwischenablage wird danach wiederhergestellt.\n\n" +
            "2. F6 — AutoClicker (5–45 CPS)\n" +
            "   • Aktiviere F6 in der App (Bereit) und drücke im Spiel F6 zum Starten oder Stoppen.\n" +
            "   • Die CPS lassen sich in den Optionen anpassen (Standard 20; über 30 erkennen manche Spiele nicht alle Klicks).\n\n" +
            "3. Mit Wardogs starten\n" +
            "   • Öffne Optionen, klicke auf \"Mit Wardogs starten (Steam)\" und füge es in die geöffneten Startoptionen ein.\n" +
            "   • Distancer+ startet mit dem Spiel und beendet sich automatisch, wenn Wardogs geschlossen wird."
        );

        public static string UpdateAvailableTitle(AppLanguage l) => Pick(l, "Distancer+ Update", "Distancer+ Güncelleme", "Distancer+ Update");
        public static string UpdateAvailableMessage(AppLanguage l, string latest, string current) => Pick(l,
            $"New version available: v{latest}\nCurrent version: v{current}\n\nDownload and update now?",
            $"Yeni sürüm mevcut: v{latest}\nMevcut sürüm: v{current}\n\nŞimdi indirip güncellemek ister misiniz?",
            $"Neue Version verfügbar: v{latest}\nAktuelle Version: v{current}\n\nJetzt herunterladen und aktualisieren?");
        public static string UpdateErrorTitle(AppLanguage l) => Pick(l, "Distancer+ Update Error", "Distancer+ Güncelleme Hatası", "Distancer+ Update-Fehler");
        public static string UpdateInvalidExe(AppLanguage l) => Pick(l,
            "The downloaded update file is not a valid executable.",
            "İndirilen güncelleme dosyası geçerli bir çalıştırılabilir dosya değil.",
            "Die heruntergeladene Update-Datei ist keine gültige ausführbare Datei.");
        public static string UpdateDownloadFailed(AppLanguage l, string error) => Pick(l,
            $"Failed to download update:\n{error}",
            $"Güncelleme indirilirken hata oluştu:\n{error}",
            $"Fehler beim Herunterladen des Updates:\n{error}");

        public static string SteamPathMismatchTitle(AppLanguage l) => Pick(l,
            "Steam Launch Path Mismatch",
            "Steam Başlatma Yolu Uyuşmuyor",
            "Steam-Startpfad stimmt nicht überein");
        public static string SteamPathMismatchMessage(AppLanguage l, string configuredPath) => Pick(l,
            $"Wardogs Steam Launch Options points to a different location:\n{configuredPath}\n\n" +
            "Because Distancer+ was moved, launching with Wardogs from Steam will not work until you update it.\n\n" +
            "Copy the new command and open Steam Launch Options now?",
            $"Steam'deki Wardogs Başlatma Seçenekleri farklı bir konumu gösteriyor:\n{configuredPath}\n\n" +
            "Distancer+ taşındığı için Steam üzerinden Wardogs ile otomatik başlatma çalışmayacaktır.\n\n" +
            "Yeni komutu kopyalayıp Steam Başlatma Seçenekleri'ni açmak ister misiniz?",
            $"Die Steam-Startoptionen für Wardogs verweisen auf einen anderen Pfad:\n{configuredPath}\n\n" +
            "Da Distancer+ verschoben wurde, funktioniert der Start mit Wardogs über Steam erst nach einer Aktualisierung.\n\n" +
            "Neuen Befehl kopieren und Steam-Startoptionen jetzt öffnen?");

        public static string MoveToProgramsBtn(AppLanguage l) => Pick(l,
            "Run recommended setup",
            "Önerilen kurulumu yap",
            "Empfohlene Einrichtung starten");
        public static string OpenFolderTooltip(AppLanguage l) => Pick(l,
            "Open file location",
            "Dosya konumunu aç",
            "Dateipfad öffnen");
        public static string OpenInSteamTooltip(AppLanguage l) => Pick(l,
            "Open Wardogs in Steam",
            "Wardogs'u Steam'de aç",
            "Wardogs in Steam öffnen");
        public static string MovePromptTitle(AppLanguage l) => Pick(l,
            "Recommended Setup",
            "Önerilen Kurulum",
            "Empfohlene Einrichtung");
        public static string MovePromptMessage(AppLanguage l, string targetDir) => Pick(l,
            "Would you like to run a quick recommended setup?\n\n" +
            "• Configure Steam to launch Distancer+ with Wardogs\n" +
            "• Enable Hide when start, Minimize to tray & Auto update\n" +
            $"• Move Distancer+ into:\n  {targetDir}",
            "Birlikte hızlı bir kurulum yapalım mı?\n\n" +
            "• Wardogs ile otomatik başlatma için Steam ayarlanır\n" +
            "• Başlangıçta gizle, tepsiye gönder ve otomatik güncelleme açılır\n" +
            $"• Distancer+ şu klasöre taşınır:\n  {targetDir}",
            "Möchtest du eine schnelle empfohlene Einrichtung durchführen?\n\n" +
            "• Steam für den automatischen Start mit Wardogs einrichten\n" +
            "• Beim Start ausblenden, Tray & Auto-Update aktivieren\n" +
            $"• Distancer+ verschieben nach:\n  {targetDir}");
        public static string MoveFailedMessage(AppLanguage l) => Pick(l,
            "Could not move the file to the Programs folder.",
            "Dosya Programs klasörüne taşınamadı.",
            "Datei konnte nicht in den Programme-Ordner verschoben werden.");

        public static string QuickSetupBody(AppLanguage l) => Pick(l,
            "When you click \"Send to Steam\":\n\n" +
            "1. The launch command for the Programs folder will be copied to your clipboard.\n" +
            "2. Wardogs Properties will open in Steam.\n" +
            "3. Paste it (Ctrl+V) into General → Launch Options (at the bottom) and close Properties.\n\n" +
            "Once Steam saves the command, recommended settings will be enabled and Distancer+ will move automatically.",
            "\"Steam'e Yolla\" butonuna bastığında:\n\n" +
            "1. Programs klasörüne ait başlatma komutunu panona kopyalayacağım.\n" +
            "2. Steam'de Wardogs Özellikler penceresi açılacak.\n" +
            "3. Genel → Başlatma Seçenekleri (en altta) kutusuna Ctrl+V ile yapıştırıp pencereyi kapat.\n\n" +
            "Yapıştırdığın algılandığında önerilen tüm ayarlar açılacak ve Distancer+ otomatik olarak Programs klasörüne taşınacak.",
            "Wenn du auf \"An Steam senden\" klickst:\n\n" +
            "1. Der Startbefehl für den Programme-Ordner wird in die Zwischenablage kopiert.\n" +
            "2. Die Wardogs-Eigenschaften öffnen sich in Steam.\n" +
            "3. Füge ihn (Strg+V) unter Allgemein → Startoptionen (unten) ein und schließe das Fenster.\n\n" +
            "Sobald der Befehl erkannt wird, werden alle empfohlenen Einstellungen aktiviert und Distancer+ automatisch verschoben.");
        public static string SendToSteamBtn(AppLanguage l) => Pick(l,
            "Send to Steam",
            "Steam'e Yolla",
            "An Steam senden");
        public static string QuickSetupWaiting(AppLanguage l) => Pick(l,
            "Copied! Waiting for paste in Steam Launch Options...",
            "Kopyalandı! Steam Başlatma Seçenekleri'ne yapıştırman bekleniyor...",
            "Kopiert! Warte auf Einfügen in den Steam-Startoptionen...");
        public static string QuickSetupDone(AppLanguage l) => Pick(l,
            "Steam setup detected! All recommended settings have been enabled and Distancer+ will now move to the Programs folder.",
            "Steam ayarı algılandı! Önerilen tüm ayarlar açıldı ve Distancer+ şimdi Programs klasörüne taşınıyor.",
            "Steam-Einrichtung erkannt! Alle empfohlenen Einstellungen wurden aktiviert und Distancer+ wird jetzt in den Programme-Ordner verschoben.");
        public static string CancelBtn(AppLanguage l) => Pick(l,
            "Cancel",
            "İptal",
            "Abbrechen");

        public static string SteamAutoLaunchCancelledTitle(AppLanguage l) => Pick(l,
            "Auto-Launch Cancelled",
            "Otomatik Başlatma İptal Edildi",
            "Autostart abgebrochen");
        public static string SteamAutoLaunchCancelledMessage(AppLanguage l) => Pick(l,
            "The command in Steam Wardogs launch options was changed or removed.\nAutomatic launch with the game has been cancelled.",
            "Steam Wardogs başlatma seçeneklerindeki komut değiştirilmiş veya silinmiş.\nOyunla otomatik başlatma iptal edildi.",
            "Der Befehl in den Steam-Startoptionen für Wardogs wurde geändert oder entfernt.\nDer automatische Start mit dem Spiel wurde abgebrochen.");
    }
}
