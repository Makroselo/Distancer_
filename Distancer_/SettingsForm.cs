using Elegant;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Distancer_
{
    internal sealed class SettingsForm : Form
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        private readonly AppSettings settings;
        private readonly Action onChanged;
        private bool steamCopied;

        private readonly Label lblRunWithWardogs;
        private readonly RButton btnCopySteam;
        private readonly Label lblSteamInfo;

        private readonly Label lblHideWhenStart;
        private readonly RButton btnHideWhenStart;

        private readonly Label lblMinimizeToTray;
        private readonly RButton btnMinimizeToTray;

        private readonly Label lblTheme;
        private readonly RButton btnThemeDark;
        private readonly RButton btnThemeLight;

        private readonly Label lblLanguage;
        private readonly RButton btnLangEn;
        private readonly RButton btnLangTr;
        private readonly RButton btnLangDe;

        private readonly RButton btnClose;

        public SettingsForm(AppSettings settings, Action onChanged)
        {
            this.settings = settings;
            this.onChanged = onChanged;

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 396);
            Font = new Font("Segoe UI", 9F);

            // 1. Run with Wardogs (Copy & Open Steam + paste location hint)
            lblRunWithWardogs = CreateRowLabel(20);

            btnCopySteam = new RButton
            {
                Location = new Point(27, 47),
                Size = new Size(366, 32),
                BorderRadius = 6,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
            btnCopySteam.Click += OnCopySteamClick;

            lblSteamInfo = new Label
            {
                Location = new Point(27, 84),
                Size = new Size(366, 20),
                Font = new Font("Segoe UI", 8F)
            };

            // 2. Hide when start (always available)
            lblHideWhenStart = CreateRowLabel(118);
            btnHideWhenStart = CreateToggleButton(277, 113);
            btnHideWhenStart.Click += (s, e) =>
            {
                settings.HideWhenStart = !settings.HideWhenStart;
                settings.Save();
                ApplyLocalizationAndTheme();
                onChanged();
            };

            // 3. Minimize to tray
            lblMinimizeToTray = CreateRowLabel(162);
            btnMinimizeToTray = CreateToggleButton(277, 157);
            btnMinimizeToTray.Click += (s, e) =>
            {
                settings.MinimizeToTray = !settings.MinimizeToTray;
                settings.Save();
                ApplyLocalizationAndTheme();
                onChanged();
            };

            // 4. Theme (G-Helper segmented pills)
            lblTheme = CreateRowLabel(206);

            btnThemeDark = CreateSegmentButton(27, 233, 179);
            btnThemeDark.Click += (s, e) => SetTheme(true);

            btnThemeLight = CreateSegmentButton(214, 233, 179);
            btnThemeLight.Click += (s, e) => SetTheme(false);

            // 5. Language (Blue G-Helper segmented pills)
            lblLanguage = CreateRowLabel(280);

            btnLangEn = CreateSegmentButton(27, 307, 117);
            btnLangEn.Click += (s, e) => SetLanguage(AppLanguage.En);

            btnLangTr = CreateSegmentButton(151, 307, 118);
            btnLangTr.Click += (s, e) => SetLanguage(AppLanguage.Tr);

            btnLangDe = CreateSegmentButton(276, 307, 117);
            btnLangDe.Click += (s, e) => SetLanguage(AppLanguage.De);

            // Close button
            btnClose = new RButton
            {
                Location = new Point(293, 352),
                Size = new Size(100, 32),
                BorderRadius = 6,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lblRunWithWardogs,
                btnCopySteam,
                lblSteamInfo,
                lblHideWhenStart,
                btnHideWhenStart,
                lblMinimizeToTray,
                btnMinimizeToTray,
                lblTheme,
                btnThemeDark,
                btnThemeLight,
                lblLanguage,
                btnLangEn,
                btnLangTr,
                btnLangDe,
                btnClose
            });

            ApplyLocalizationAndTheme();
        }

        private static Label CreateRowLabel(int y) => new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Location = new Point(27, y)
        };

        private static RButton CreateToggleButton(int x, int y) => new RButton
        {
            Location = new Point(x, y),
            Size = new Size(116, 34),
            BorderRadius = 6,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
        };

        private static RButton CreateSegmentButton(int x, int y, int width) => new RButton
        {
            Location = new Point(x, y),
            Size = new Size(width, 32),
            BorderRadius = 6,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
        };

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateTitleBarTheme();
        }

        private void UpdateTitleBarTheme()
        {
            if (!IsHandleCreated)
                return;

            int useDark = settings.DarkTheme ? 1 : 0;
            DwmSetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int));
        }

        private void OnCopySteamClick(object? sender, EventArgs e)
        {
            string command = SteamHelper.BuildLaunchCommand(Application.ExecutablePath);
            Clipboard.SetText(command);

            bool openedProperties = SteamHelper.TryOpenWardogsLaunchOptions();
            steamCopied = true;
            lblSteamInfo.Text = openedProperties
                ? Strings.SteamCopiedFound(settings.Language)
                : Strings.SteamCopiedNotFound(settings.Language);
            lblSteamInfo.ForeColor = settings.DarkTheme
                ? Color.FromArgb(155, 215, 155)
                : Color.FromArgb(30, 125, 55);
        }

        private void SetTheme(bool dark)
        {
            if (settings.DarkTheme == dark)
                return;

            settings.DarkTheme = dark;
            settings.Save();
            ApplyLocalizationAndTheme();
            onChanged();
        }

        private void SetLanguage(AppLanguage language)
        {
            if (settings.Language == language)
                return;

            settings.Language = language;
            settings.Save();
            ApplyLocalizationAndTheme();
            onChanged();
        }

        private void ApplyLocalizationAndTheme()
        {
            AppLanguage lang = settings.Language;
            bool dark = settings.DarkTheme;

            Text = Strings.SettingsTitle(lang);
            lblRunWithWardogs.Text = Strings.RunWithWardogs(lang);
            btnCopySteam.Text = Strings.CopyOpenSteam(lang);
            if (!steamCopied)
                lblSteamInfo.Text = Strings.SteamHint(lang);

            lblHideWhenStart.Text = Strings.HideWhenStart(lang);
            lblMinimizeToTray.Text = Strings.MinimizeToTray(lang);
            lblTheme.Text = Strings.ThemeLabel(lang);
            btnThemeDark.Text = Strings.ThemeDark(lang);
            btnThemeLight.Text = Strings.ThemeLight(lang);
            lblLanguage.Text = Strings.LanguageLabel(lang);
            btnLangEn.Text = "English";
            btnLangTr.Text = "Türkçe";
            btnLangDe.Text = "Deutsch";
            btnClose.Text = Strings.CloseBtn(lang);

            Color bg = dark ? Color.FromArgb(28, 28, 28) : Color.FromArgb(243, 244, 248);
            Color fg = dark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(28, 28, 34);
            Color activeBtnFg = dark ? Color.White : Color.FromArgb(28, 28, 34);
            Color dimmed = dark ? Color.Gray : Color.FromArgb(125, 128, 138);
            Color btnBg = dark ? Color.FromArgb(43, 43, 43) : Color.FromArgb(230, 232, 238);
            Color btnBorder = dark ? Color.FromArgb(72, 72, 72) : Color.FromArgb(175, 180, 190);
            Color accentGreen = dark ? Color.LightGreen : Color.FromArgb(46, 160, 67);
            Color accentBlue = dark ? Color.FromArgb(56, 189, 248) : Color.FromArgb(0, 120, 215);
            Color infoColor = steamCopied
                ? (dark ? Color.FromArgb(155, 215, 155) : Color.FromArgb(30, 125, 55))
                : dimmed;

            BackColor = bg;
            ForeColor = fg;

            lblRunWithWardogs.ForeColor = fg;
            lblHideWhenStart.ForeColor = fg;
            lblMinimizeToTray.ForeColor = fg;
            lblTheme.ForeColor = fg;
            lblLanguage.ForeColor = fg;
            lblSteamInfo.ForeColor = infoColor;

            btnCopySteam.DarkMode = dark;
            btnCopySteam.BackColor = btnBg;
            btnCopySteam.ForeColor = activeBtnFg;
            btnCopySteam.FlatAppearance.BorderColor = btnBorder;

            ApplyToggleStyle(btnHideWhenStart, settings.HideWhenStart, lang, dark, btnBg, activeBtnFg, dimmed, accentGreen);
            ApplyToggleStyle(btnMinimizeToTray, settings.MinimizeToTray, lang, dark, btnBg, activeBtnFg, dimmed, accentGreen);

            // Theme pills
            ApplySegmentStyle(btnThemeDark, dark, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentGreen);
            ApplySegmentStyle(btnThemeLight, !dark, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentGreen);

            // Language pills (Blue)
            ApplySegmentStyle(btnLangEn, lang == AppLanguage.En, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentBlue);
            ApplySegmentStyle(btnLangTr, lang == AppLanguage.Tr, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentBlue);
            ApplySegmentStyle(btnLangDe, lang == AppLanguage.De, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentBlue);

            btnClose.DarkMode = dark;
            btnClose.BackColor = btnBg;
            btnClose.ForeColor = activeBtnFg;
            btnClose.FlatAppearance.BorderColor = btnBorder;

            UpdateTitleBarTheme();
        }

        private static void ApplyToggleStyle(
            RButton button,
            bool isOn,
            AppLanguage lang,
            bool dark,
            Color btnBg,
            Color activeFg,
            Color dimmed,
            Color accentGreen)
        {
            button.DarkMode = dark;
            button.BackColor = btnBg;
            button.Activated = isOn;
            button.Text = isOn ? Strings.BtnActive(lang) : Strings.BtnInactive(lang);
            button.ForeColor = isOn ? activeFg : dimmed;
            button.BorderColor = isOn ? accentGreen : dimmed;
            button.FlatAppearance.BorderColor = dimmed;
        }

        private static void ApplySegmentStyle(
            RButton button,
            bool selected,
            bool dark,
            Color btnBg,
            Color activeFg,
            Color dimmed,
            Color restBorder,
            Color accentColor)
        {
            button.DarkMode = dark;
            button.BackColor = btnBg;
            button.Activated = selected;
            button.ForeColor = selected ? activeFg : dimmed;
            button.BorderColor = selected ? accentColor : restBorder;
            button.FlatAppearance.BorderColor = restBorder;
        }
    }
}
