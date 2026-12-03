using Elegant;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        private readonly RButton? btnMoveToPrograms;
        private readonly ToolTip toolTip = new ToolTip();

        private readonly Label? lblRunWithWardogs;
        private readonly RButton? btnCopySteam;
        private readonly Label? lblSteamInfo;

        private readonly Label lblHideWhenStart;
        private readonly RButton btnHideWhenStart;

        private readonly Label lblMinimizeToTray;
        private readonly RButton btnMinimizeToTray;

        private readonly Label lblAutoUpdate;
        private readonly RButton btnAutoUpdate;

        private readonly Label lblTheme;
        private readonly RButton btnThemeDark;
        private readonly RButton btnThemeLight;

        private readonly Label lblLanguage;
        private readonly RButton btnLangEn;
        private readonly RButton btnLangTr;
        private readonly RButton btnLangDe;

        private readonly RButton btnOpenFolder;
        private readonly RButton btnClose;

        public SettingsForm(AppSettings settings, Action onChanged)
        {
            this.settings = settings;
            this.onChanged = onChanged;

            bool showMoveToPrograms = !InstallHelper.IsInstalledInPrograms();
            bool showSteamSection = !SteamHelper.IsWardogsConfiguredForPath(Application.ExecutablePath);

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9F);

            int y = 20;

            if (showMoveToPrograms)
            {
                btnMoveToPrograms = new RButton
                {
                    Location = new Point(27, 18),
                    Size = new Size(366, 34),
                    BorderRadius = 6,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    Activated = true
                };
                btnMoveToPrograms.Click += (s, e) =>
                {
                    using var quickSetup = new QuickSetupForm(settings, () =>
                    {
                        ApplyLocalizationAndTheme();
                        onChanged();
                    });
                    quickSetup.ShowDialog(this);
                };
                Controls.Add(btnMoveToPrograms);
                y += 46;
            }

            // 1. Run with Wardogs (shown only when Steam isn't already configured for this exe)
            if (showSteamSection)
            {
                lblRunWithWardogs = CreateRowLabel(y);

                btnCopySteam = new RButton
                {
                    Location = new Point(27, y + 27),
                    Size = new Size(366, 32),
                    BorderRadius = 6,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };
                btnCopySteam.Click += OnCopySteamClick;

                lblSteamInfo = new Label
                {
                    Location = new Point(27, y + 64),
                    Size = new Size(366, 20),
                    Font = new Font("Segoe UI", 8F)
                };

                Controls.AddRange(new Control[] { lblRunWithWardogs, btnCopySteam, lblSteamInfo });
                y += 98;
            }

            // 2. Hide when start (always available)
            lblHideWhenStart = CreateRowLabel(y);
            btnHideWhenStart = CreateToggleButton(277, y - 5);
            btnHideWhenStart.Click += (s, e) =>
            {
                settings.HideWhenStart = !settings.HideWhenStart;
                settings.Save();
                ApplyLocalizationAndTheme();
                onChanged();
            };
            y += 44;

            // 3. Minimize to tray
            lblMinimizeToTray = CreateRowLabel(y);
            btnMinimizeToTray = CreateToggleButton(277, y - 5);
            btnMinimizeToTray.Click += (s, e) =>
            {
                settings.MinimizeToTray = !settings.MinimizeToTray;
                settings.Save();
                ApplyLocalizationAndTheme();
                onChanged();
            };
            y += 44;

            // 4. Auto update
            lblAutoUpdate = CreateRowLabel(y);
            btnAutoUpdate = CreateToggleButton(277, y - 5);
            btnAutoUpdate.Click += (s, e) =>
            {
                settings.AutoUpdate = !settings.AutoUpdate;
                settings.Save();
                ApplyLocalizationAndTheme();
                onChanged();
            };
            y += 44;

            // 5. Theme (G-Helper segmented pills)
            lblTheme = CreateRowLabel(y);

            btnThemeDark = CreateSegmentButton(27, y + 27, 179);
            btnThemeDark.Click += (s, e) => SetTheme(true);

            btnThemeLight = CreateSegmentButton(214, y + 27, 179);
            btnThemeLight.Click += (s, e) => SetTheme(false);
            y += 74;

            // 6. Language (Blue G-Helper segmented pills)
            lblLanguage = CreateRowLabel(y);

            btnLangEn = CreateSegmentButton(27, y + 27, 117);
            btnLangEn.Click += (s, e) => SetLanguage(AppLanguage.En);

            btnLangTr = CreateSegmentButton(151, y + 27, 118);
            btnLangTr.Click += (s, e) => SetLanguage(AppLanguage.Tr);

            btnLangDe = CreateSegmentButton(276, y + 27, 117);
            btnLangDe.Click += (s, e) => SetLanguage(AppLanguage.De);
            y += 72;

            // Open file location button (bottom-left)
            btnOpenFolder = new RButton
            {
                Location = new Point(27, y),
                Size = new Size(34, 32),
                BorderRadius = 6,
                ImageAlign = ContentAlignment.MiddleCenter
            };
            btnOpenFolder.Click += (s, e) => InstallHelper.OpenCurrentLocation();

            // Close button
            btnClose = new RButton
            {
                Location = new Point(293, y),
                Size = new Size(100, 32),
                BorderRadius = 6,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
            btnClose.Click += (s, e) => Close();

            ClientSize = new Size(420, y + 44);

            Controls.AddRange(new Control[]
            {
                lblHideWhenStart,
                btnHideWhenStart,
                lblMinimizeToTray,
                btnMinimizeToTray,
                lblAutoUpdate,
                btnAutoUpdate,
                lblTheme,
                btnThemeDark,
                btnThemeLight,
                lblLanguage,
                btnLangEn,
                btnLangTr,
                btnLangDe,
                btnOpenFolder,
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
            if (lblSteamInfo != null)
            {
                lblSteamInfo.Text = openedProperties
                    ? Strings.SteamCopiedFound(settings.Language)
                    : Strings.SteamCopiedNotFound(settings.Language);
                lblSteamInfo.ForeColor = settings.DarkTheme
                    ? Color.FromArgb(155, 215, 155)
                    : Color.FromArgb(30, 125, 55);
            }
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
            if (lblRunWithWardogs != null)
                lblRunWithWardogs.Text = Strings.RunWithWardogs(lang);
            if (btnCopySteam != null)
                btnCopySteam.Text = Strings.CopyOpenSteam(lang);
            if (lblSteamInfo != null && !steamCopied)
                lblSteamInfo.Text = Strings.SteamHint(lang);

            lblHideWhenStart.Text = Strings.HideWhenStart(lang);
            lblMinimizeToTray.Text = Strings.MinimizeToTray(lang);
            lblAutoUpdate.Text = Strings.AutoUpdate(lang);
            lblTheme.Text = Strings.ThemeLabel(lang);
            btnThemeDark.Text = Strings.ThemeDark(lang);
            btnThemeLight.Text = Strings.ThemeLight(lang);
            lblLanguage.Text = Strings.LanguageLabel(lang);
            btnLangEn.Text = "English";
            btnLangTr.Text = "Türkçe";
            btnLangDe.Text = "Deutsch";
            btnClose.Text = Strings.CloseBtn(lang);
            toolTip.SetToolTip(btnOpenFolder, Strings.OpenFolderTooltip(lang));
            if (btnMoveToPrograms != null)
                btnMoveToPrograms.Text = Strings.MoveToProgramsBtn(lang);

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

            if (lblRunWithWardogs != null)
                lblRunWithWardogs.ForeColor = fg;
            lblHideWhenStart.ForeColor = fg;
            lblMinimizeToTray.ForeColor = fg;
            lblAutoUpdate.ForeColor = fg;
            lblTheme.ForeColor = fg;
            lblLanguage.ForeColor = fg;
            if (lblSteamInfo != null)
                lblSteamInfo.ForeColor = infoColor;

            if (btnMoveToPrograms != null)
            {
                btnMoveToPrograms.DarkMode = dark;
                btnMoveToPrograms.BackColor = btnBg;
                btnMoveToPrograms.ForeColor = activeBtnFg;
                btnMoveToPrograms.BorderColor = accentBlue;
                btnMoveToPrograms.FlatAppearance.BorderColor = accentBlue;
            }

            if (btnCopySteam != null)
            {
                btnCopySteam.DarkMode = dark;
                btnCopySteam.BackColor = btnBg;
                btnCopySteam.ForeColor = activeBtnFg;
                btnCopySteam.FlatAppearance.BorderColor = btnBorder;
            }

            Color accentOrange = dark ? Color.FromArgb(251, 146, 60) : Color.FromArgb(234, 88, 12);

            ApplyToggleStyle(btnHideWhenStart, settings.HideWhenStart, lang, dark, btnBg, activeBtnFg, dimmed, accentGreen);
            ApplyToggleStyle(btnMinimizeToTray, settings.MinimizeToTray, lang, dark, btnBg, activeBtnFg, dimmed, accentGreen);
            ApplyToggleStyle(btnAutoUpdate, settings.AutoUpdate, lang, dark, btnBg, activeBtnFg, dimmed, accentGreen, accentOrange);

            // Theme pills
            ApplySegmentStyle(btnThemeDark, dark, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentGreen);
            ApplySegmentStyle(btnThemeLight, !dark, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentGreen);

            // Language pills (Blue)
            ApplySegmentStyle(btnLangEn, lang == AppLanguage.En, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentBlue);
            ApplySegmentStyle(btnLangTr, lang == AppLanguage.Tr, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentBlue);
            ApplySegmentStyle(btnLangDe, lang == AppLanguage.De, dark, btnBg, activeBtnFg, dimmed, btnBorder, accentBlue);

            btnOpenFolder.DarkMode = dark;
            btnOpenFolder.BackColor = btnBg;
            btnOpenFolder.ForeColor = activeBtnFg;
            btnOpenFolder.FlatAppearance.BorderColor = btnBorder;
            Image? prevFolderImg = btnOpenFolder.Image;
            btnOpenFolder.Image = CreateFolderIcon(activeBtnFg);
            prevFolderImg?.Dispose();

            btnClose.DarkMode = dark;
            btnClose.BackColor = btnBg;
            btnClose.ForeColor = activeBtnFg;
            btnClose.FlatAppearance.BorderColor = btnBorder;

            UpdateTitleBarTheme();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                toolTip.Dispose();
                btnOpenFolder.Image?.Dispose();
            }
            base.Dispose(disposing);
        }

        private static Bitmap CreateFolderIcon(Color strokeColor)
        {
            var bmp = new Bitmap(16, 16);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var pen = new Pen(strokeColor, 1.5f)
            {
                LineJoin = LineJoin.Round,
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };

            PointF[] folderOutline =
            {
                new PointF(1.8f, 4.0f),
                new PointF(1.8f, 12.6f),
                new PointF(14.2f, 12.6f),
                new PointF(14.2f, 5.4f),
                new PointF(7.6f, 5.4f),
                new PointF(6.3f, 3.6f),
                new PointF(2.4f, 3.6f),
                new PointF(1.8f, 4.0f)
            };
            g.DrawPolygon(pen, folderOutline);
            return bmp;
        }

        private static void ApplyToggleStyle(
            RButton button,
            bool isOn,
            AppLanguage lang,
            bool dark,
            Color btnBg,
            Color activeFg,
            Color dimmed,
            Color accentGreen,
            Color? offBorder = null)
        {
            button.DarkMode = dark;
            button.BackColor = btnBg;
            button.Activated = isOn || offBorder.HasValue;
            button.Text = isOn ? Strings.BtnActive(lang) : Strings.BtnInactive(lang);
            button.ForeColor = isOn ? activeFg : (offBorder ?? dimmed);
            button.BorderColor = isOn ? accentGreen : (offBorder ?? dimmed);
            button.FlatAppearance.BorderColor = offBorder ?? dimmed;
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
