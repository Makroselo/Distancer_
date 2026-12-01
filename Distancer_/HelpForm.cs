using Elegant;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Distancer_
{
    internal sealed class HelpForm : Form
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        private readonly bool darkTheme;

        public HelpForm(AppSettings settings)
        {
            darkTheme = settings.DarkTheme;
            AppLanguage lang = settings.Language;

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(460, 310);
            Font = new Font("Segoe UI", 9.5F);
            Text = Strings.HelpTitle(lang);

            Color bg = darkTheme ? Color.FromArgb(28, 28, 28) : Color.FromArgb(243, 244, 248);
            Color fg = darkTheme ? Color.FromArgb(240, 240, 240) : Color.FromArgb(28, 28, 34);
            Color boxBg = darkTheme ? Color.FromArgb(38, 38, 38) : Color.White;
            Color btnBg = darkTheme ? Color.FromArgb(43, 43, 43) : Color.FromArgb(230, 232, 238);
            Color btnBorder = darkTheme ? Color.FromArgb(72, 72, 72) : Color.FromArgb(175, 180, 190);

            BackColor = bg;
            ForeColor = fg;

            var txtBody = new TextBox
            {
                Location = new Point(18, 18),
                Size = new Size(424, 232),
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = ScrollBars.Vertical,
                BackColor = boxBg,
                ForeColor = fg,
                Font = new Font("Segoe UI", 9F),
                Text = Strings.HelpBody(lang).Replace("\n", Environment.NewLine),
                TabStop = false
            };

            var btnClose = new RButton
            {
                Location = new Point(342, 262),
                Size = new Size(100, 32),
                BorderRadius = 6,
                DarkMode = darkTheme,
                BackColor = btnBg,
                ForeColor = fg,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Text = Strings.CloseBtn(lang)
            };
            btnClose.FlatAppearance.BorderColor = btnBorder;
            btnClose.Click += (s, e) => Close();

            Controls.Add(txtBody);
            Controls.Add(btnClose);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int useDark = darkTheme ? 1 : 0;
            DwmSetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int));
        }
    }
}
