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

    public class ModernSlider : Control
    {
        private int _min = 5;
        private int _max = 50;
        private float _displayMax = 50f;
        private float _animStartMax = 50f;
        private float _animTargetMax = 50f;
        private long _animStartTicks;
        private int _animDurationMs = 260;
        private System.Windows.Forms.Timer? _animTimer;
        private int _step = 5;
        private int _value = 20;
        private int _defaultMark = 20;
        private int _warningThreshold = 30;
        private int _dangerThreshold = 45;
        private int _voidThreshold = 80;
        private float _jitterX;
        private float _jitterY;
        private bool _dragging;
        private bool _darkMode = true;

        public event EventHandler? ValueChanged;

        public int Min
        {
            get => _min;
            set { _min = value; Invalidate(); }
        }

        public int Max
        {
            get => _max;
            set
            {
                _max = value;
                _displayMax = value;
                _animTimer?.Stop();
                Invalidate();
            }
        }

        public void AnimateMaxTo(int targetMax, int durationMs = 260)
        {
            _max = targetMax;
            if (!IsHandleCreated || !Visible || Math.Abs(_displayMax - targetMax) < 0.5f)
            {
                _displayMax = targetMax;
                _animTimer?.Stop();
                Invalidate();
                return;
            }

            _animStartMax = _displayMax;
            _animTargetMax = targetMax;
            _animDurationMs = Math.Max(60, durationMs);
            _animStartTicks = System.Diagnostics.Stopwatch.GetTimestamp();

            if (_animTimer == null)
            {
                _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
                _animTimer.Tick += (s, e) =>
                {
                    double elapsedMs = (System.Diagnostics.Stopwatch.GetTimestamp() - _animStartTicks) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                    double t = Math.Max(0.0, Math.Min(1.0, elapsedMs / _animDurationMs));
                    double eased = 1.0 - Math.Pow(1.0 - t, 3.0); // CubicEaseOut
                    _displayMax = (float)(_animStartMax + (_animTargetMax - _animStartMax) * eased);
                    Invalidate();

                    if (t >= 1.0)
                    {
                        _displayMax = _animTargetMax;
                        _animTimer?.Stop();
                        Invalidate();
                    }
                };
            }

            if (!_animTimer.Enabled)
                _animTimer.Start();
        }

        public int Step
        {
            get => _step;
            set { _step = Math.Max(1, value); Invalidate(); }
        }

        public int DefaultMark
        {
            get => _defaultMark;
            set { _defaultMark = value; Invalidate(); }
        }

        public int WarningThreshold
        {
            get => _warningThreshold;
            set { _warningThreshold = value; Invalidate(); }
        }

        public int DangerThreshold
        {
            get => _dangerThreshold;
            set { _dangerThreshold = value; Invalidate(); }
        }

        public int VoidThreshold
        {
            get => _voidThreshold;
            set { _voidThreshold = value; Invalidate(); }
        }

        public void SetJitter(float dx, float dy)
        {
            if (Math.Abs(_jitterX - dx) < 0.05f && Math.Abs(_jitterY - dy) < 0.05f)
                return;
            _jitterX = dx;
            _jitterY = dy;
            Invalidate();
        }

        public bool DarkMode
        {
            get => _darkMode;
            set { _darkMode = value; Invalidate(); }
        }

        public Color AccentColor { get; set; } = Color.FromArgb(56, 189, 248);
        public Color WarningColor { get; set; } = Color.FromArgb(251, 146, 60);
        public Color DangerColor { get; set; } = Color.FromArgb(239, 68, 68);

        public int Value
        {
            get => _value;
            set
            {
                int snapped = SnapValue(value);
                if (_value == snapped)
                    return;
                _value = snapped;
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public ModernSlider()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint |
                ControlStyles.Selectable,
                true);
            Cursor = Cursors.Hand;
            Size = new Size(180, 28);
        }

        private int SnapValue(int raw)
        {
            int clamped = Math.Max(_min, Math.Min(_max, raw));
            int offset = clamped - _min;
            int snapped = _min + (int)Math.Round(offset / (double)_step) * _step;
            return Math.Max(_min, Math.Min(_max, snapped));
        }

        private float GetPad() => Math.Max(8f, Height * 0.34f);

        private float ValueToX(float val)
        {
            float pad = GetPad();
            float trackW = Math.Max(1f, Width - pad * 2f);
            float denom = Math.Max(1f, _displayMax - _min);
            float t = Math.Max(0f, Math.Min(1f, (val - _min) / denom));
            return pad + t * trackW;
        }

        private void UpdateValueFromX(int mouseX)
        {
            float pad = GetPad();
            float trackW = Math.Max(1f, Width - pad * 2f);
            float t = Math.Max(0f, Math.Min(1f, (mouseX - pad) / trackW));
            int raw = _min + (int)Math.Round(t * (_max - _min));
            Value = raw;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                Focus();
                _dragging = true;
                Capture = true;
                UpdateValueFromX(e.X);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
                UpdateValueFromX(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_dragging)
            {
                _dragging = false;
                Capture = false;
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Value = _value + (e.Delta > 0 ? _step : -_step);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left || keyData == Keys.Down)
            {
                Value = _value - _step;
                return true;
            }
            if (keyData == Keys.Right || keyData == Keys.Up)
            {
                Value = _value + _step;
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = Parent?.BackColor ?? (_darkMode ? Color.FromArgb(28, 28, 28) : Color.FromArgb(218, 221, 227));
            using (var bgBrush = new SolidBrush(bg))
                g.FillRectangle(bgBrush, ClientRectangle);

            float cy = Height / 2f;
            float trackH = Math.Max(4f, Height * 0.16f);
            float thumbR = Math.Max(6f, Height * 0.28f);

            float xMin = ValueToX(_min);
            float xMax = ValueToX(_displayMax);
            float xVal = ValueToX(_value);
            float xWarn = ValueToX(_warningThreshold);
            float xDanger = ValueToX(_dangerThreshold);
            float xVoid = ValueToX(_voidThreshold);
            float xDef = ValueToX(_defaultMark);

            Color baseTrack = _darkMode ? Color.FromArgb(62, 62, 68) : Color.FromArgb(200, 204, 214);
            Color warnTrack = Color.FromArgb(_darkMode ? 85 : 70, WarningColor);
            Color dangerTrack = Color.FromArgb(_darkMode ? 95 : 80, DangerColor);
            Color defTickColor = _darkMode ? Color.FromArgb(165, 170, 180) : Color.FromArgb(100, 105, 118);

            // Base track (Min..WarningThreshold)
            using (var pen = new Pen(baseTrack, trackH) { StartCap = LineCap.Round, EndCap = LineCap.Flat })
                g.DrawLine(pen, xMin, cy, xWarn, cy);

            // Warning zone track (WarningThreshold..DangerThreshold)
            using (var pen = new Pen(warnTrack, trackH) { StartCap = LineCap.Flat, EndCap = LineCap.Flat })
                g.DrawLine(pen, xWarn, cy, xDanger, cy);

            // Danger zone track (DangerThreshold..min(Max, VoidThreshold)) — beyond VoidThreshold stays invisible (bg)
            float xDangerTrackEnd = Math.Min(xMax, xVoid);
            if (xDangerTrackEnd > xDanger)
            {
                using var pen = new Pen(dangerTrack, trackH) { StartCap = LineCap.Flat, EndCap = LineCap.Round };
                g.DrawLine(pen, xDanger, cy, xDangerTrackEnd, cy);
            }

            // Active fill (Min..min(Value, WarningThreshold))
            float xNormalEnd = Math.Min(xVal, xWarn);
            if (xNormalEnd > xMin)
            {
                using var pen = new Pen(AccentColor, trackH) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(pen, xMin, cy, xNormalEnd, cy);
            }

            // Active fill in warning zone (WarningThreshold..min(Value, DangerThreshold))
            if (xVal > xWarn)
            {
                float xWarnEnd = Math.Min(xVal, xDanger);
                using var pen = new Pen(WarningColor, trackH) { StartCap = LineCap.Flat, EndCap = LineCap.Round };
                g.DrawLine(pen, xWarn, cy, xWarnEnd, cy);
            }

            // Active fill in danger zone (DangerThreshold..min(Value, VoidThreshold)) — invisible beyond 80
            if (xVal > xDanger)
            {
                float xDangerFillEnd = Math.Min(xVal, xVoid);
                using var pen = new Pen(DangerColor, trackH) { StartCap = LineCap.Flat, EndCap = LineCap.Round };
                g.DrawLine(pen, xDanger, cy, xDangerFillEnd, cy);
            }

            // Tick marks at DefaultMark (20), WarningThreshold (30), and DangerThreshold (45)
            float tickHalf = trackH * 0.5f + 4f;
            using (var defPen = new Pen(defTickColor, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(defPen, xDef, cy - tickHalf, xDef, cy + tickHalf);

            using (var warnPen = new Pen(WarningColor, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(warnPen, xWarn, cy - tickHalf, xWarn, cy + tickHalf);

            using (var dangerPen = new Pen(DangerColor, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(dangerPen, xDanger, cy - tickHalf, xDanger, cy + tickHalf);

            // End-of-bar mark at VoidThreshold (80) when expanded beyond 80
            if (_displayMax > _voidThreshold + 0.5f)
            {
                using var voidPen = new Pen(Color.FromArgb(190, DangerColor), 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(voidPen, xVoid, cy - tickHalf, xVoid, cy + tickHalf);
            }

            // Thumb
            if (_value > _voidThreshold)
            {
                // Ghost/void thumb beyond 80 (with subtle jitter when set)
                float tx = xVal + _jitterX;
                float ty = cy + _jitterY;
                using (var outerBrush = new SolidBrush(bg))
                    g.FillEllipse(outerBrush, tx - thumbR - 1f, ty - thumbR - 1f, (thumbR + 1f) * 2f, (thumbR + 1f) * 2f);
                using (var ringPen = new Pen(Color.FromArgb(190, DangerColor), 1.6f))
                    g.DrawEllipse(ringPen, tx - thumbR, ty - thumbR, thumbR * 2f, thumbR * 2f);
            }
            else
            {
                Color thumbColor = _value >= _dangerThreshold
                    ? DangerColor
                    : (_value > _warningThreshold ? WarningColor : AccentColor);
                using (var outerBrush = new SolidBrush(bg))
                    g.FillEllipse(outerBrush, xVal - thumbR - 1.5f, cy - thumbR - 1.5f, (thumbR + 1.5f) * 2f, (thumbR + 1.5f) * 2f);
                using (var thumbBrush = new SolidBrush(thumbColor))
                    g.FillEllipse(thumbBrush, xVal - thumbR, cy - thumbR, thumbR * 2f, thumbR * 2f);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer?.Stop();
                _animTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}