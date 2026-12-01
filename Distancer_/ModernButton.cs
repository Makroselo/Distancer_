using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Elegant
{
    public class RButton : Button
    {
        // Design tokens
        private const float HoverShiftAmount = 0.04f;
        private const float ActiveTopLighten = 0.15f;
        private const float RestTopLighten = 0.1f;
        private const int ActiveBgTopAlpha = 32;
        private const float ActiveBgEndFraction = 0.20f;

        private int borderSize = 5;
        private Size lastRegionSize = Size.Empty;
        private int lastRegionRadius = -1;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int BorderRadius { get; set; } = 5;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor { get; set; } = Color.FromArgb(220, 53, 69);

        private bool activated = false;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Activated
        {
            get => activated;
            set
            {
                if (activated != value)
                {
                    activated = value;
                    AccessibleDescription = activated ? "Active" : null;
                    Invalidate();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Secondary { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Borderless { get; set; } = false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool DarkMode { get; set; } = true;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool FlatTheme { get; set; } = false;

        protected override bool ShowFocusCues => false;

        public RButton()
        {
            DoubleBuffered = true;
            UseMnemonic = false;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.BorderColor = Color.FromArgb(65, 65, 65);
            BackColor = Color.FromArgb(43, 43, 43);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            Cursor = Cursors.Hand;

            BackColorChanged += (s, e) => UpdateHoverColor();
            UpdateHoverColor();
        }

        private void UpdateHoverColor()
        {
            int lum = (BackColor.R * 30 + BackColor.G * 59 + BackColor.B * 11) / 100;
            Color target = lum > 128 ? Color.Black : Color.White;
            FlatAppearance.MouseOverBackColor = Shift(BackColor, target, HoverShiftAmount);
            FlatAppearance.MouseDownBackColor = Shift(BackColor, target, HoverShiftAmount * 2f);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static Color Shift(Color from, Color target, float amount)
        {
            return Color.FromArgb(from.A,
                Clamp((int)(from.R + (target.R - from.R) * amount), 0, 255),
                Clamp((int)(from.G + (target.G - from.G) * amount), 0, 255),
                Clamp((int)(from.B + (target.B - from.B) * amount), 0, 255));
        }

        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = Math.Max(1f, radius * 2F);

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void DrawGradientBorder(Graphics g, Rectangle rect, Color baseColor, int radius, float width, PenAlignment alignment, float topLighten)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using GraphicsPath path = GetFigurePath(rect, radius);
            if (topLighten <= 0f)
            {
                using Pen pen = new Pen(baseColor, width) { Alignment = alignment };
                g.DrawPath(pen, path);
                return;
            }

            Color topColor = Shift(baseColor, Color.White, topLighten);
            using LinearGradientBrush gradBrush = new LinearGradientBrush(
                new PointF(0, rect.Top),
                new PointF(0, rect.Bottom),
                topColor,
                baseColor);
            using Pen gradPen = new Pen(gradBrush, width) { Alignment = alignment };
            g.DrawPath(gradPen, path);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);

            float ratio = pevent.Graphics.DpiX / 192.0f;
            int border = (int)Math.Round((ratio * borderSize - 1) / 2) * 2 + 1;
            int radius = (int)Math.Round(ratio * BorderRadius, MidpointRounding.AwayFromZero);

            Rectangle rectSurface = ClientRectangle;
            Color parentBg = Parent?.BackColor ?? Color.FromArgb(28, 28, 28);

            using (GraphicsPath pathSurface = GetFigurePath(rectSurface, radius + border))
            using (Pen penSurface = new Pen(parentBg, border))
            {
                pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int totalRadius = radius + border;
                if (lastRegionSize != rectSurface.Size || lastRegionRadius != totalRadius)
                {
                    lastRegionSize = rectSurface.Size;
                    lastRegionRadius = totalRadius;
                    Region?.Dispose();
                    Region = new Region(pathSurface);
                }
                pevent.Graphics.DrawPath(penSurface, pathSurface);

                bool drawActive = Enabled && !Borderless && activated && BorderColor.A > 0;
                bool drawRest = Enabled && !Borderless && !activated && FlatAppearance.BorderColor.A > 0 && !FlatTheme;

                if (drawActive)
                {
                    Rectangle borderRect = new Rectangle(border, border, rectSurface.Width - 2 * border, rectSurface.Height - 2 * border);

                    Color bgTop = Color.FromArgb(ActiveBgTopAlpha, BorderColor);
                    Color bgTransparent = Color.FromArgb(0, BorderColor);
                    float bgEndPos = ActiveBgEndFraction;

                    using (GraphicsPath bgPath = GetFigurePath(borderRect, radius))
                    using (LinearGradientBrush bgBrush = new LinearGradientBrush(
                        DarkMode ? new PointF(0, borderRect.Y) : new PointF(0, borderRect.Bottom),
                        DarkMode ? new PointF(0, borderRect.Bottom) : new PointF(0, borderRect.Y),
                        bgTop, bgTransparent))
                    {
                        bgBrush.InterpolationColors = new ColorBlend
                        {
                            Colors = new[] { bgTop, bgTransparent, bgTransparent },
                            Positions = new[] { 0f, bgEndPos, 1f }
                        };
                        if (!FlatTheme)
                            pevent.Graphics.FillPath(bgBrush, bgPath);
                    }

                    DrawGradientBorder(pevent.Graphics, borderRect, BorderColor, radius, border, PenAlignment.Outset, FlatTheme ? 0f : ActiveTopLighten);
                }
                else if (drawRest)
                {
                    int inset = border / 2 + 1;
                    Rectangle borderRect = new Rectangle(inset, inset, rectSurface.Width - 2 * inset, rectSurface.Height - 2 * inset);
                    DrawGradientBorder(pevent.Graphics, borderRect, FlatAppearance.BorderColor, radius + border - inset, 1f, PenAlignment.Inset, RestTopLighten);
                }
            }

            if (!Enabled && ForeColor != SystemColors.ControlText)
            {
                var rect = pevent.ClipRectangle;
                if (Image is not null)
                {
                    rect.Y += Image.Height;
                    rect.Height -= Image.Height;
                }
                else
                {
                    using (var brush = new SolidBrush(parentBg))
                        pevent.Graphics.FillRectangle(brush, rect);
                    using (var brush = new SolidBrush(BackColor))
                        pevent.Graphics.FillRectangle(brush, rect);
                }
                TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak;
                TextRenderer.DrawText(pevent.Graphics, Text, Font, rect, Color.Gray, flags);
            }

            if (!Enabled && !Borderless && activated && BorderColor.A > 0)
            {
                Rectangle borderRect = new Rectangle(border, border, rectSurface.Width - 2 * border, rectSurface.Height - 2 * border);
                DrawGradientBorder(pevent.Graphics, borderRect, BorderColor, radius, border, PenAlignment.Outset, FlatTheme ? 0f : ActiveTopLighten);
            }
        }
    }
}