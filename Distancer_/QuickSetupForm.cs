using Elegant;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Distancer_
{
    internal sealed class QuickSetupForm : Form
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        private readonly AppSettings settings;
        private readonly Action onChanged;
        private readonly System.Windows.Forms.Timer pollTimer;
        private readonly Label lblStatus;
        private bool completed;

        public QuickSetupForm(AppSettings settings, Action onChanged)
        {
            this.settings = settings;
            this.onChanged = onChanged;

            AppLanguage lang = settings.Language;
            bool dark = settings.DarkTheme;

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 290);
            Font = new Font("Segoe UI", 9F);
            Text = Strings.MovePromptTitle(lang);

            Color bg = dark ? Color.FromArgb(28, 28, 28) : Color.FromArgb(243, 244, 248);
            Color fg = dark ? Color.FromArgb(240, 240, 240) : Color.FromArgb(28, 28, 34);
            Color dimmed = dark ? Color.Gray : Color.FromArgb(125, 128, 138);
            Color btnBg = dark ? Color.FromArgb(43, 43, 43) : Color.FromArgb(230, 232, 238);
            Color btnBorder = dark ? Color.FromArgb(72, 72, 72) : Color.FromArgb(175, 180, 190);
            Color accentBlue = dark ? Color.FromArgb(56, 189, 248) : Color.FromArgb(0, 120, 215);

            BackColor = bg;
            ForeColor = fg;

            var lblBody = new Label
            {
                Location = new Point(24, 20),
                Size = new Size(392, 162),
                Font = new Font("Segoe UI", 9F),
                ForeColor = fg,
                Text = Strings.QuickSetupBody(lang)
            };

            var btnSendToSteam = new RButton
            {
                Location = new Point(24, 192),
                Size = new Size(392, 34),
                BorderRadius = 6,
                DarkMode = dark,
                BackColor = btnBg,
                ForeColor = dark ? Color.White : fg,
                Activated = true,
                BorderColor = accentBlue,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Text = Strings.SendToSteamBtn(lang)
            };
            btnSendToSteam.FlatAppearance.BorderColor = accentBlue;

            lblStatus = new Label
            {
                Location = new Point(24, 232),
                Size = new Size(276, 36),
                Font = new Font("Segoe UI", 8F),
                ForeColor = dimmed,
                Text = string.Empty
            };

            var btnCancel = new RButton
            {
                Location = new Point(316, 240),
                Size = new Size(100, 32),
                BorderRadius = 6,
                DarkMode = dark,
                BackColor = btnBg,
                ForeColor = dark ? Color.White : fg,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Text = Strings.CancelBtn(lang)
            };
            btnCancel.FlatAppearance.BorderColor = btnBorder;
            btnCancel.Click += (s, e) => Close();

            pollTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            pollTimer.Tick += (s, e) => CheckSteamConfiguration();

            btnSendToSteam.Click += (s, e) =>
            {
                string command = SteamHelper.BuildLaunchCommand(InstallHelper.TargetExePath);
                Clipboard.SetText(command);
                SteamHelper.TryOpenWardogsLaunchOptions();

                lblStatus.ForeColor = dark ? Color.FromArgb(155, 215, 155) : Color.FromArgb(30, 125, 55);
                lblStatus.Text = Strings.QuickSetupWaiting(lang);

                if (!CheckSteamConfiguration())
                    pollTimer.Start();
            };

            Controls.AddRange(new Control[]
            {
                lblBody,
                btnSendToSteam,
                lblStatus,
                btnCancel
            });
        }

        private bool CheckSteamConfiguration()
        {
            if (completed || IsDisposed)
                return false;

            if (!SteamHelper.IsWardogsConfiguredForPath(InstallHelper.TargetExePath))
                return false;

            completed = true;
            pollTimer.Stop();

            SteamHelper.BringFormToFront(this);

            settings.HideWhenStart = true;
            settings.MinimizeToTray = true;
            settings.AutoUpdate = true;
            settings.SteamLaunchConfigured = true;
            settings.Save();
            onChanged();

            AppLanguage lang = settings.Language;
            MessageBox.Show(
                this,
                Strings.QuickSetupDone(lang),
                Strings.MovePromptTitle(lang),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            if (!InstallHelper.MoveToProgramsAndRestart())
            {
                MessageBox.Show(
                    this,
                    Strings.MoveFailedMessage(lang),
                    Strings.MovePromptTitle(lang),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
            }

            return true;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int useDark = settings.DarkTheme ? 1 : 0;
            DwmSetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pollTimer.Stop();
                pollTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
