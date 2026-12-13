using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace AntiAFKPro
{
    internal static class Theme
    {
        public static readonly Color Background = Color.FromArgb(7, 7, 10);
        public static readonly Color Background2 = Color.FromArgb(13, 13, 18);
        public static readonly Color Card = Color.FromArgb(16, 16, 21);
        public static readonly Color CardBorder = Color.FromArgb(34, 34, 44);
        public static readonly Color Divider = Color.FromArgb(28, 28, 37);
        public static readonly Color Input = Color.FromArgb(25, 25, 32);
        public static readonly Color InputBorder = Color.FromArgb(44, 44, 57);
        public static readonly Color Hover = Color.FromArgb(33, 33, 43);
        public static readonly Color Text = Color.FromArgb(238, 238, 245);
        public static readonly Color Muted = Color.FromArgb(150, 150, 166);
        public static readonly Color Dim = Color.FromArgb(96, 96, 110);
        public static readonly Color White = Color.FromArgb(247, 247, 250);
        public static readonly Color WhiteHover = Color.FromArgb(255, 255, 255);
        public static readonly Color Accent = Color.FromArgb(138, 128, 255);
        public static readonly Color Accent2 = Color.FromArgb(92, 224, 202);
        public static readonly Color Good = Color.FromArgb(110, 231, 183);
        public static readonly Color Warn = Color.FromArgb(250, 204, 121);
        public static readonly Color LogBack = Color.FromArgb(12, 12, 16);
    }

    internal static class Draw
    {
        public static GraphicsPath Rounded(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int max = Math.Min(rect.Width, rect.Height) / 2;
            if (radius > max) radius = max;
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color Lerp(Color from, Color to, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            return Color.FromArgb(
                (int)(from.A + (to.A - from.A) * t),
                (int)(from.R + (to.R - from.R) * t),
                (int)(from.G + (to.G - from.G) * t),
                (int)(from.B + (to.B - from.B) * t));
        }

        public static Color Alpha(Color color, int alpha)
        {
            if (alpha < 0) alpha = 0;
            if (alpha > 255) alpha = 255;
            return Color.FromArgb(alpha, color.R, color.G, color.B);
        }

        public static float Diff(Color a, Color b)
        {
            return Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B);
        }

        public static void Glow(Graphics g, float cx, float cy, float radius, Color color, int alpha)
        {
            if (radius <= 1f || alpha <= 0) return;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(cx - radius, cy - radius, radius * 2f, radius * 2f);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(alpha, color.R, color.G, color.B);
                    brush.SurroundColors = new Color[] { Color.FromArgb(0, color.R, color.G, color.B) };
                    brush.FocusScales = new PointF(0.15f, 0.15f);
                    g.FillPath(brush, path);
                }
            }
        }

        public static void Chevron(Graphics g, float cx, float cy, float size, Color color, bool up)
        {
            using (Pen pen = new Pen(color, 1.7f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                PointF[] pts;
                if (up)
                {
                    pts = new PointF[] {
                        new PointF(cx - size, cy + size * 0.55f),
                        new PointF(cx, cy - size * 0.55f),
                        new PointF(cx + size, cy + size * 0.55f)
                    };
                }
                else
                {
                    pts = new PointF[] {
                        new PointF(cx - size, cy - size * 0.55f),
                        new PointF(cx, cy + size * 0.55f),
                        new PointF(cx + size, cy - size * 0.55f)
                    };
                }
                g.DrawLines(pen, pts);
            }
        }
    }

    internal static class LogoArt
    {
        public static GraphicsPath Build(float ox, float oy, float s)
        {
            GraphicsPath p = new GraphicsPath();
            p.StartFigure();
            p.AddLine(ox + 0.575f * s, oy + 0.265f * s, ox + 0.468f * s, oy + 0.487f * s);
            p.StartFigure();
            p.AddBezier(
                ox + 0.575f * s, oy + 0.265f * s,
                ox + 0.632f * s, oy + 0.397f * s,
                ox + 0.724f * s, oy + 0.642f * s,
                ox + 0.800f * s, oy + 0.775f * s);
            p.StartFigure();
            p.AddBezier(
                ox + 0.365f * s, oy + 0.500f * s,
                ox + 0.245f * s, oy + 0.470f * s,
                ox + 0.178f * s, oy + 0.565f * s,
                ox + 0.225f * s, oy + 0.645f * s);
            p.AddBezier(
                ox + 0.225f * s, oy + 0.645f * s,
                ox + 0.258f * s, oy + 0.717f * s,
                ox + 0.352f * s, oy + 0.700f * s,
                ox + 0.432f * s, oy + 0.655f * s);
            p.AddBezier(
                ox + 0.432f * s, oy + 0.655f * s,
                ox + 0.545f * s, oy + 0.598f * s,
                ox + 0.665f * s, oy + 0.668f * s,
                ox + 0.800f * s, oy + 0.775f * s);
            return p;
        }

        public static void Draw(Graphics g, RectangleF box, Color color, bool glow)
        {
            float s = Math.Min(box.Width, box.Height);
            float ox = box.X + (box.Width - s) / 2f;
            float oy = box.Y + (box.Height - s) / 2f;

            if (glow)
            {
                using (GraphicsPath halo = Build(ox, oy, s))
                using (Pen pen = new Pen(Color.FromArgb(38, color.R, color.G, color.B), Math.Max(4f, s * 0.20f)))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;
                    g.DrawPath(pen, halo);
                }
            }

            using (GraphicsPath path = Build(ox, oy, s))
            using (Pen pen = new Pen(color, Math.Max(1.5f, s * 0.092f)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawPath(pen, path);
            }
        }
    }
    internal sealed class AuroraPanel : Control
    {
        private readonly System.Windows.Forms.Timer _timer;
        private float _phase;
        private bool _live = true;

        public AuroraPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Theme.Background;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 110;
            _timer.Tick += delegate
            {
                if (_live && Visible)
                {
                    _phase += 0.055f;
                    Invalidate();
                }
            };
            _timer.Start();
        }

        public void SetLive(bool live)
        {
            _live = live;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (LinearGradientBrush brush = new LinearGradientBrush(rect, Theme.Background, Theme.Background2, 90f))
            {
                g.FillRectangle(brush, rect);
            }

            float sx = (float)Math.Sin(_phase);
            float cx = (float)Math.Cos(_phase * 0.9f);
            Draw.Glow(g, Width * 0.16f + sx * 26f, -30f + cx * 22f, Width * 0.74f, Theme.Accent, 42);
            Draw.Glow(g, Width * 1.02f - sx * 22f, Height * 0.88f, Width * 0.66f, Theme.Accent2, 24);
            Draw.Glow(g, Width * 0.52f, Height * 0.44f, Width * 0.95f, Color.FromArgb(92, 88, 150), 12);
        }
    }

    internal sealed class LogoMark : Control
    {
        public LogoMark()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(44, 44);
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Draw.Rounded(rect, 13))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height)),
                    Color.FromArgb(20, 20, 26), Color.FromArgb(8, 8, 11), 90f))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(Color.FromArgb(45, 45, 58), 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            RectangleF box = new RectangleF(7f, 7f, Width - 14f, Height - 14f);
            LogoArt.Draw(g, box, Color.FromArgb(245, 245, 250), true);
        }
    }

    internal sealed class ModernButton : Control
    {
        public enum ButtonStyle
        {
            Primary,
            Secondary
        }

        public enum ButtonGlyph
        {
            None,
            Play,
            Stop
        }

        private ButtonStyle _style;
        private ButtonGlyph _glyph;
        private bool _hover;
        private bool _pressed;
        private float _anim;
        private float _press;
        private readonly System.Windows.Forms.Timer _timer;

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI Semibold", 10f);
            Cursor = Cursors.Hand;
            TabStop = false;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 15;
            _timer.Tick += delegate { Animate(); };
        }

        public ButtonStyle Style
        {
            get { return _style; }
            set { _style = value; Invalidate(); }
        }

        public ButtonGlyph Glyph
        {
            get { return _glyph; }
            set { _glyph = value; Invalidate(); }
        }

        private void Animate()
        {
            float hoverTarget = _hover ? 1f : 0f;
            float pressTarget = _pressed ? 1f : 0f;
            _anim += (hoverTarget - _anim) * 0.25f;
            _press += (pressTarget - _press) * 0.35f;
            bool settled = Math.Abs(hoverTarget - _anim) < 0.015f && Math.Abs(pressTarget - _press) < 0.015f;
            if (settled)
            {
                _anim = hoverTarget;
                _press = pressTarget;
                _timer.Stop();
            }
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            _timer.Start();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            _pressed = false;
            _timer.Start();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) { _pressed = true; _timer.Start(); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _pressed = false;
            _timer.Start();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _hover = false;
            _anim = 0f;
            _press = 0f;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int inset = (int)Math.Round(_press * 1.5);
            Rectangle rect = new Rectangle(1 + inset, 1 + inset, Width - 3 - inset * 2, Height - 3 - inset * 2);
            if (rect.Width < 4 || rect.Height < 4) return;
            int radius = Math.Min(18, rect.Height / 2);

            Color fillTop;
            Color fillBottom;
            Color textColor;
            Color borderColor;

            if (_style == ButtonStyle.Primary)
            {
                fillTop = Draw.Lerp(Color.FromArgb(248, 248, 252), Color.FromArgb(255, 255, 255), _anim);
                fillBottom = Draw.Lerp(Color.FromArgb(222, 222, 234), Color.FromArgb(236, 236, 246), _anim);
                textColor = Color.FromArgb(10, 10, 14);
                borderColor = Color.FromArgb(255, 255, 255);
            }
            else
            {
                fillTop = Draw.Lerp(Color.FromArgb(24, 24, 31), Color.FromArgb(36, 36, 47), _anim);
                fillBottom = Draw.Lerp(Color.FromArgb(17, 17, 23), Color.FromArgb(26, 26, 35), _anim);
                textColor = Theme.Text;
                borderColor = Draw.Lerp(Color.FromArgb(48, 48, 62), Color.FromArgb(78, 78, 98), _anim);
            }

            if (!Enabled)
            {
                fillTop = Color.FromArgb(22, 22, 28);
                fillBottom = Color.FromArgb(18, 18, 24);
                textColor = Theme.Dim;
                borderColor = Color.FromArgb(34, 34, 44);
            }

            if (_style == ButtonStyle.Primary && Enabled)
            {
                for (int i = 3; i >= 1; i--)
                {
                    Rectangle halo = new Rectangle(rect.X - i * 2, rect.Y - i * 2, rect.Width + i * 4, rect.Height + i * 4);
                    using (GraphicsPath hp = Draw.Rounded(halo, radius + i * 2))
                    using (SolidBrush hb = new SolidBrush(Draw.Alpha(Theme.Accent, (int)(5 * _anim))))
                    {
                        g.FillPath(hb, hp);
                    }
                }
            }

            using (GraphicsPath path = Draw.Rounded(rect, radius))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(rect, fillTop, fillBottom, 90f))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(borderColor, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            Size textSize = TextRenderer.MeasureText(Text, Font);
            int glyphWidth = _glyph == ButtonGlyph.None ? 0 : 22;
            int totalWidth = textSize.Width + glyphWidth;
            int tx = (Width - totalWidth) / 2;
            int cy = Height / 2;

            if (_glyph == ButtonGlyph.Play)
            {
                Point[] tri = new Point[] {
                    new Point(tx + 1, cy - 6),
                    new Point(tx + 1, cy + 6),
                    new Point(tx + 11, cy)
                };
                using (SolidBrush brush = new SolidBrush(textColor))
                {
                    g.FillPolygon(brush, tri);
                }
            }
            else if (_glyph == ButtonGlyph.Stop)
            {
                using (SolidBrush brush = new SolidBrush(textColor))
                {
                    g.FillRectangle(brush, tx + 1, cy - 5, 10, 10);
                }
            }

            TextRenderer.DrawText(g, Text, Font, new Rectangle(tx + glyphWidth, 0, textSize.Width + 4, Height),
                textColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }
    internal sealed class ToggleSwitch : Control
    {
        private bool _checked;
        private float _pos;
        private readonly System.Windows.Forms.Timer _timer;

        public event EventHandler CheckedChanged;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(46, 26);
            BackColor = Theme.Card;
            Cursor = Cursors.Hand;
            TabStop = false;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 18;
            _timer.Tick += delegate { Tick(); };
        }

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value) return;
                _checked = value;
                _timer.Start();
                Invalidate();
                EventHandler handler = CheckedChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        private void Tick()
        {
            float target = _checked ? 1f : 0f;
            _pos += (target - _pos) * 0.30f;
            if (Math.Abs(target - _pos) < 0.015f)
            {
                _pos = target;
                _timer.Stop();
            }
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (Enabled) Checked = !_checked;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            float w = Width;
            float h = Height;
            Rectangle track = new Rectangle(0, 4, Width - 1, Height - 9);
            int radius = track.Height / 2;

            Color offTop = Enabled ? Color.FromArgb(38, 38, 49) : Color.FromArgb(27, 27, 35);
            Color offBottom = Enabled ? Color.FromArgb(27, 27, 35) : Color.FromArgb(22, 22, 28);
            Color onTop = Enabled ? Theme.Accent : Theme.Dim;
            Color onBottom = Enabled ? Theme.Accent2 : Theme.Dim;

            if (_pos > 0.01f && Enabled)
            {
                for (int i = 2; i >= 1; i--)
                {
                    Rectangle halo = new Rectangle(-i, 4 - i, Width - 1 + i * 2, Height - 9 + i * 2);
                    using (GraphicsPath hp = Draw.Rounded(halo, radius + i))
                    using (SolidBrush hb = new SolidBrush(Draw.Alpha(Theme.Accent, (int)(14 * _pos))))
                    {
                        g.FillPath(hb, hp);
                    }
                }
            }

            using (GraphicsPath path = Draw.Rounded(track, radius))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height)),
                    Draw.Lerp(offTop, onTop, _pos), Draw.Lerp(offBottom, onBottom, _pos), 90f))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(Draw.Lerp(Color.FromArgb(52, 52, 66), Draw.Alpha(Theme.Accent, 190), _pos), 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            float knobSize = h - 12f;
            float x = 3f + _pos * (w - knobSize - 6f);
            float y = (h - knobSize) / 2f;

            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
            {
                g.FillEllipse(shadow, x, y + 1f, knobSize, knobSize);
            }
            Color knobColor = Enabled ? Color.FromArgb(250, 250, 255) : Color.FromArgb(120, 120, 132);
            using (SolidBrush brush = new SolidBrush(knobColor))
            {
                g.FillEllipse(brush, x, y, knobSize, knobSize);
            }
        }
    }

    internal sealed class StatusPill : Control
    {
        private string _text = "";
        private Color _dotTarget = Theme.Dim;
        private Color _dotCurrent = Theme.Dim;
        private Color _textTarget = Theme.Muted;
        private Color _textCurrent = Theme.Muted;
        private bool _pulse;
        private float _phase;
        private float _textAlpha = 1f;
        private readonly System.Windows.Forms.Timer _timer;

        public StatusPill()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(212, 32);
            TabStop = false;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 33;
            _timer.Tick += delegate { Tick(); };
        }

        public void SetStatus(string text, Color dot, bool pulse, Color textColor)
        {
            if (_text != text)
            {
                _text = text;
                _textAlpha = 0f;
            }
            _dotTarget = dot;
            _textTarget = textColor;
            _pulse = pulse;
            _timer.Start();
            Invalidate();
        }

        private void Tick()
        {
            _phase += 0.2f;
            if (_phase > 1000f) _phase = 0f;
            _dotCurrent = Draw.Lerp(_dotCurrent, _dotTarget, 0.20f);
            _textCurrent = Draw.Lerp(_textCurrent, _textTarget, 0.20f);
            if (_textAlpha < 1f) _textAlpha = Math.Min(1f, _textAlpha + 0.14f);

            bool settled = !_pulse
                && _textAlpha >= 1f
                && Draw.Diff(_dotCurrent, _dotTarget) < 3f
                && Draw.Diff(_textCurrent, _textTarget) < 3f;
            if (settled) _timer.Stop();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Draw.Rounded(rect, Height / 2))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height)),
                    Color.FromArgb(23, 23, 30), Color.FromArgb(15, 15, 21), 90f))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(Color.FromArgb(42, 42, 54), 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            float cy = Height / 2f;
            float pulse = _pulse ? (float)(0.5 + 0.5 * Math.Sin(_phase)) : 0f;
            if (_pulse)
            {
                float halo = 5.5f + pulse * 4f;
                using (SolidBrush brush = new SolidBrush(Draw.Alpha(_dotCurrent, (int)(60 - pulse * 30))))
                {
                    g.FillEllipse(brush, 17f - halo, cy - halo, halo * 2f, halo * 2f);
                }
            }
            using (SolidBrush brush = new SolidBrush(_dotCurrent))
            {
                g.FillEllipse(brush, 13f, cy - 3.5f, 7f, 7f);
            }

            using (Font font = new Font("Segoe UI", 8.5f))
            using (SolidBrush brush = new SolidBrush(Draw.Alpha(_textCurrent, (int)(255f * _textAlpha))))
            using (StringFormat format = new StringFormat())
            {
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.DrawString(_text, font, brush, new RectangleF(28f, 0f, Width - 38f, Height), format);
            }
        }
    }

    internal sealed class WindowGlyph : Control
    {
        public enum GlyphKind
        {
            Minimize,
            Close
        }

        private readonly GlyphKind _kind;
        private bool _hover;

        public WindowGlyph(GlyphKind kind)
        {
            _kind = kind;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(26, 26);
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_hover)
            {
                Color fill = _kind == GlyphKind.Close
                    ? Color.FromArgb(52, 226, 80, 96)
                    : Color.FromArgb(34, 255, 255, 255);
                using (GraphicsPath path = Draw.Rounded(new Rectangle(1, 1, Width - 3, Height - 3), 9))
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }
            }

            Color color = _hover && _kind == GlyphKind.Close
                ? Color.FromArgb(255, 170, 180)
                : (_hover ? Theme.White : Theme.Muted);
            float cx = Width / 2f;
            float cy = Height / 2f;

            using (Pen pen = new Pen(color, 1.5f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                if (_kind == GlyphKind.Minimize)
                {
                    g.DrawLine(pen, cx - 5f, cy, cx + 5f, cy);
                }
                else
                {
                    g.DrawLine(pen, cx - 4.5f, cy - 4.5f, cx + 4.5f, cy + 4.5f);
                    g.DrawLine(pen, cx + 4.5f, cy - 4.5f, cx - 4.5f, cy + 4.5f);
                }
            }
        }
    }
    internal sealed class CardPanel : Panel
    {
        public int Radius = 18;
        public Color FillColor = Theme.Card;
        public Color BorderColor = Theme.CardBorder;

        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Draw.Rounded(rect, Radius))
            using (SolidBrush brush = new SolidBrush(FillColor))
            {
                g.FillPath(brush, path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Draw.Rounded(rect, Radius))
            using (Pen pen = new Pen(BorderColor, 1f))
            {
                g.DrawPath(pen, path);
            }

            using (Pen pen = new Pen(Color.FromArgb(16, 255, 255, 255), 1f))
            {
                g.DrawLine(pen, Radius, 1, Width - Radius - 1, 1);
            }
        }
    }

    internal sealed class DarkNumeric : Control
    {
        private readonly TextBox _box;
        private decimal _min;
        private decimal _max = 100;
        private decimal _value;
        private decimal _increment = 1;
        private bool _suppress;
        private bool _focused;
        private int _hoverArrow;
        private int _pressArrow = -1;

        public event EventHandler ValueChanged;

        public DarkNumeric()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Card;
            Height = 26;

            _box = new TextBox();
            _box.BorderStyle = BorderStyle.None;
            _box.BackColor = Theme.Input;
            _box.ForeColor = Theme.Text;
            _box.Font = new Font("Segoe UI", 9f);
            _box.TextAlign = HorizontalAlignment.Left;
            _box.KeyDown += OnBoxKeyDown;
            _box.Leave += delegate { Commit(true); _focused = false; Invalidate(); };
            _box.TextChanged += delegate { if (!_suppress) Commit(false); };
            _box.GotFocus += delegate { _focused = true; Invalidate(); };
            _box.LostFocus += delegate { _focused = false; Invalidate(); };
            Controls.Add(_box);
            UpdateText();
        }

        public decimal Minimum
        {
            get { return _min; }
            set { _min = value; if (_value < _min) Value = _min; }
        }

        public decimal Maximum
        {
            get { return _max; }
            set { _max = value; if (_value > _max) Value = _max; }
        }

        public decimal Increment
        {
            get { return _increment; }
            set { _increment = value <= 0 ? 1 : value; }
        }

        public decimal Value
        {
            get { return _value; }
            set
            {
                decimal v = value;
                if (v < _min) v = _min;
                if (v > _max) v = _max;
                if (v == _value)
                {
                    UpdateText();
                    return;
                }
                _value = v;
                UpdateText();
                OnValueChanged();
            }
        }

        private void UpdateText()
        {
            _suppress = true;
            _box.Text = _value.ToString(CultureInfo.InvariantCulture);
            _suppress = false;
        }

        private void Commit(bool clamp)
        {
            decimal parsed;
            if (decimal.TryParse(_box.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out parsed))
            {
                decimal v = parsed;
                if (v < _min) v = _min;
                if (v > _max) v = _max;
                if (v != _value)
                {
                    _value = v;
                    OnValueChanged();
                }
                if (clamp) UpdateText();
            }
            else if (clamp)
            {
                UpdateText();
            }
        }

        private void OnBoxKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up) { Value += Increment; e.Handled = true; }
            else if (e.KeyCode == Keys.Down) { Value -= Increment; e.Handled = true; }
            else if (e.KeyCode == Keys.Enter) { Commit(true); e.Handled = true; e.SuppressKeyPress = true; }
        }

        private void OnValueChanged()
        {
            EventHandler handler = ValueChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_box == null) return;
            int spinWidth = 24;
            int boxWidth = Math.Max(10, Width - spinWidth - 20);
            _box.Bounds = new Rectangle(12, (Height - _box.PreferredHeight) / 2,
                boxWidth, _box.PreferredHeight);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color border = !Enabled ? Theme.InputBorder
                : (_focused ? Draw.Alpha(Theme.Accent, 200) : Theme.InputBorder);
            using (GraphicsPath path = Draw.Rounded(rect, 9))
            {
                using (SolidBrush brush = new SolidBrush(Enabled ? Theme.Input : Color.FromArgb(21, 21, 27)))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(border, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            int spinLeft = Width - 25;
            for (int i = 0; i < 2; i++)
            {
                Rectangle zone = new Rectangle(spinLeft, 1 + i * ((Height - 2) / 2), 24, (Height - 2) / 2);
                bool hover = Enabled && _hoverArrow == i + 1;
                if (hover)
                {
                    using (GraphicsPath hp = Draw.Rounded(new Rectangle(zone.X + 1, zone.Y + 1, zone.Width - 2, zone.Height - 2), 7))
                    using (SolidBrush hb = new SolidBrush(Color.FromArgb(38, 38, 50)))
                    {
                        g.FillPath(hb, hp);
                    }
                }
                Color arrow = !Enabled ? Theme.Dim : (hover ? Theme.White : Theme.Muted);
                Draw.Chevron(g, spinLeft + 12f, zone.Y + zone.Height / 2f, 3.2f, arrow, i == 0);
            }

            if (Enabled)
            {
                using (Pen pen = new Pen(Theme.InputBorder, 1f))
                {
                    g.DrawLine(pen, spinLeft + 4, Height / 2, Width - 5, Height / 2);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hit = 0;
            if (Enabled && e.X >= Width - 26)
            {
                hit = e.Y < Height / 2 ? 1 : 2;
            }
            if (hit != _hoverArrow)
            {
                _hoverArrow = hit;
                Cursor = hit > 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverArrow != 0)
            {
                _hoverArrow = 0;
                Cursor = Cursors.Default;
                Invalidate();
            }
            _pressArrow = -1;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled) return;
            if (e.X >= Width - 26 && e.Button == MouseButtons.Left)
            {
                _pressArrow = e.Y < Height / 2 ? 1 : 2;
                if (_pressArrow == 1) Value += Increment; else Value -= Increment;
                _box.Focus();
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _pressArrow = -1;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _box.Enabled = Enabled;
            _box.ForeColor = Enabled ? Theme.Text : Theme.Dim;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            _box.Focus();
        }
    }
    internal sealed class DarkSelect : Control
    {
        private readonly List<string> _items = new List<string>();
        private int _selectedIndex = -1;
        private bool _open;
        private bool _hover;

        public event EventHandler SelectedIndexChanged;

        public DarkSelect()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Card;
            ForeColor = Theme.Text;
            Height = 26;
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        public List<string> Items { get { return _items; } }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set
            {
                int v = value;
                if (v < -1) v = -1;
                if (v >= _items.Count) v = _items.Count - 1;
                if (v == _selectedIndex) return;
                _selectedIndex = v;
                Invalidate();
                EventHandler handler = SelectedIndexChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        public string SelectedItem
        {
            get { return _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color border = !Enabled ? Theme.InputBorder
                : (_open || _hover ? Draw.Alpha(Theme.Accent, 190) : Theme.InputBorder);
            using (GraphicsPath path = Draw.Rounded(rect, 9))
            {
                using (SolidBrush brush = new SolidBrush(Enabled ? Theme.Input : Color.FromArgb(21, 21, 27)))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(border, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            using (SolidBrush brush = new SolidBrush(Enabled ? Theme.Text : Theme.Dim))
            using (StringFormat format = new StringFormat())
            {
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                using (Font font = new Font("Segoe UI", 9f))
                {
                    g.DrawString(SelectedItem ?? "", font, brush,
                        new RectangleF(12f, 0f, Width - 42f, Height), format);
                }
            }

            Draw.Chevron(g, Width - 16f, Height / 2f, 3.3f,
                Enabled ? (_open ? Theme.White : Theme.Muted) : Theme.Dim, _open);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled || _items.Count == 0 || _open) return;

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.BackColor = Theme.Input;
            menu.ForeColor = Theme.Text;
            menu.ShowImageMargin = false;
            menu.ShowCheckMargin = false;
            menu.Padding = new Padding(6);
            menu.Renderer = new DarkMenuRenderer();
            menu.Font = new Font("Segoe UI", 9.25f);
            menu.MinimumSize = new Size(Width, 0);
            menu.Closed += delegate { _open = false; Invalidate(); };

            for (int i = 0; i < _items.Count; i++)
            {
                int index = i;
                ToolStripMenuItem item = new ToolStripMenuItem(_items[i]);
                item.Padding = new Padding(10, 5, 10, 5);
                item.ForeColor = index == _selectedIndex ? Theme.White : Theme.Text;
                if (index == _selectedIndex) item.Font = new Font("Segoe UI Semibold", 9.25f, FontStyle.Bold);
                item.Click += delegate { SelectedIndex = index; };
                menu.Items.Add(item);
            }

            menu.Opened += delegate
            {
                if (menu.Width < 60 || menu.Height < 20) return;
                using (GraphicsPath path = Draw.Rounded(new Rectangle(0, 0, menu.Width, menu.Height), 10))
                {
                    menu.Region = new Region(path);
                }
            };

            _open = true;
            Invalidate();
            menu.Show(this, new Point(0, Height + 4));
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }
    }

    internal sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            using (GraphicsPath path = Draw.Rounded(rect, 10))
            {
                using (SolidBrush brush = new SolidBrush(Theme.Input))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(Theme.InputBorder, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected)
            {
                Rectangle rect = new Rectangle(4, 1, e.Item.Width - 8, e.Item.Height - 2);
                using (GraphicsPath path = Draw.Rounded(rect, 7))
                using (SolidBrush brush = new SolidBrush(Theme.Hover))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Selected ? Theme.White : e.Item.ForeColor;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (Pen pen = new Pen(Theme.InputBorder))
            {
                int y = e.Item.Height / 2;
                e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
            }
        }
    }

    internal sealed class LogView : Control
    {
        private sealed class Entry
        {
            public string Time;
            public string Text;
        }

        private readonly List<Entry> _entries = new List<Entry>();
        private float _newest = 1f;
        private readonly System.Windows.Forms.Timer _timer;

        public LogView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.LogBack;
            Font = new Font("Consolas", 8.25f);
            TabStop = false;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 16;
            _timer.Tick += delegate
            {
                _newest += 0.12f;
                if (_newest >= 1f)
                {
                    _newest = 1f;
                    _timer.Stop();
                }
                Invalidate();
            };
        }

        public void Add(string message)
        {
            Entry entry = new Entry();
            entry.Time = DateTime.Now.ToString("HH:mm:ss");
            entry.Text = message;
            _entries.Add(entry);
            while (_entries.Count > 300) _entries.RemoveAt(0);
            _newest = 0f;
            _timer.Start();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int lineHeight = 17;
            int maxLines = Math.Max(1, (Height + 2) / lineHeight);
            int start = Math.Max(0, _entries.Count - maxLines);
            int count = _entries.Count - start;
            float baseY = Height - count * lineHeight + 1f;

            using (Font font = new Font("Consolas", 8.25f))
            {
                for (int i = 0; i < count; i++)
                {
                    Entry entry = _entries[start + i];
                    bool last = start + i == _entries.Count - 1;
                    float alpha = last ? _newest : 1f;
                    float y = baseY + i * lineHeight + (last ? (1f - alpha) * 6f : 0f);

                    using (SolidBrush timeBrush = new SolidBrush(Draw.Alpha(Theme.Dim, (int)(235 * alpha))))
                    {
                        g.DrawString(entry.Time, font, timeBrush, 0f, y);
                    }

                    Region oldClip = g.Clip;
                    g.SetClip(new RectangleF(60f, y - 1f, Width - 60f, lineHeight));
                    using (SolidBrush textBrush = new SolidBrush(Draw.Alpha(Color.FromArgb(186, 186, 198), (int)(255 * alpha))))
                    {
                        g.DrawString(entry.Text, font, textBrush, 62f, y);
                    }
                    g.Clip = oldClip;
                }
            }
        }
    }
    internal static class Native
    {
        public const uint WM_NULL = 0x0000;
        public const uint WM_KEYDOWN = 0x0100;
        public const uint WM_KEYUP = 0x0101;
        public const uint WM_LBUTTONDOWN = 0x0201;
        public const uint WM_LBUTTONUP = 0x0202;
        public const uint WM_HOTKEY = 0x0312;
        public const int MK_LBUTTON = 0x0001;
        public const uint VK_SPACE = 0x20;
        public const uint VK_A = 0x41;
        public const uint VK_D = 0x44;
        public const int MOD_NOREPEAT = 0x4000;

        public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const uint MOUSEEVENTF_LEFTUP = 0x0004;
        public const uint KEYEVENTF_KEYUP = 0x0002;

        public const int SW_RESTORE = 9;
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const int WM_NCLBUTTONDOWN = 0x00A1;
        public const int HTCAPTION = 2;
        public static readonly IntPtr HWND_BOTTOM = (IntPtr)1;

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        public static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, IntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, IntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        public static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        public static void ForceForeground(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero) return;
            keybd_event(0x12, 0, 0, IntPtr.Zero);
            Thread.Sleep(40);
            SetForegroundWindow(hWnd);
            Thread.Sleep(40);
            keybd_event(0x12, 0, 2, IntPtr.Zero);
        }

        public static void BeginDrag(Control control)
        {
            if (control == null) return;
            control.MouseDown += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left) return;
                Control source = sender as Control;
                if (source == null) return;
                Form form = source.FindForm();
                if (form == null) return;
                ReleaseCapture();
                SendMessage(form.Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
            };
        }

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
    }

    internal sealed class FoundWindow
    {
        public IntPtr Handle;
        public string Title;
        public string Process;
        public bool Visible;
        public bool Minimized;
        public int ClientWidth;
        public int ClientHeight;
    }

    internal static class GameWindow
    {
        public const string ProcessName = "FortniteClient-Win64-Shipping";
        public const string TitlePart = "Fortnite";

        private static readonly object Sync = new object();
        private static FoundWindow _cached;
        private static DateTime _cachedAt = DateTime.MinValue;
        private const int CacheMs = 800;

        public static FoundWindow Find()
        {
            lock (Sync)
            {
                if (_cached != null && (DateTime.UtcNow - _cachedAt).TotalMilliseconds < CacheMs)
                {
                    return _cached;
                }
                _cached = FindNow();
                _cachedAt = DateTime.UtcNow;
                return _cached;
            }
        }

        private static FoundWindow FindNow()
        {
            Process[] processes;
            try { processes = Process.GetProcessesByName(ProcessName); }
            catch { return null; }

            FoundWindow best = null;
            int bestScore = -1;

            foreach (Process process in processes)
            {
                try
                {
                    IntPtr handle = process.MainWindowHandle;
                    if (handle == IntPtr.Zero) continue;

                    string title = GetTitle(handle);
                    Native.RECT rc;
                    Native.GetClientRect(handle, out rc);
                    int w = rc.Right - rc.Left;
                    int h = rc.Bottom - rc.Top;
                    bool visible = Native.IsWindowVisible(handle);
                    bool iconic = Native.IsIconic(handle);
                    bool titleMatch = title.IndexOf(TitlePart, StringComparison.OrdinalIgnoreCase) >= 0;

                    int score = 20;
                    if (titleMatch) score += 10;
                    if (visible) score += 4;
                    if (iconic) score += 2;
                    if (w > 0 && h > 0) score += 1;
                    score += Math.Min(5, (w * h) / 400000);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = new FoundWindow();
                        best.Handle = handle;
                        best.Title = title;
                        best.Process = ProcessName + ".exe";
                        best.Visible = visible;
                        best.Minimized = iconic;
                        best.ClientWidth = w;
                        best.ClientHeight = h;
                    }
                }
                catch { }
                finally { process.Dispose(); }
            }

            return best;
        }

        private static string GetTitle(IntPtr hWnd)
        {
            StringBuilder sb = new StringBuilder(512);
            Native.GetWindowText(hWnd, sb, sb.Capacity);
            return sb.ToString();
        }
    }
    internal sealed class MacroEngine
    {
        private readonly object _sync = new object();
        private Thread _thread;
        private volatile bool _running;
        private volatile bool _mouseDown;

        public int Backend;
        public bool HoldLmb = true;
        public int LmbMode;
        public uint FireKeyVk = 0x4B; // K
        public int ImpulseMs = 100;
        public int RefreshMs = 1000;
        public int HoldMs = 50;
        public bool JumpEnabled = true;
        public int JumpSeconds = 10;
        public bool PreventMinimize = true;
        public bool SpamAdEnabled;
        public int SpamIntervalMs = 40;

        public IntPtr TargetHandle;
        public string TargetDescription = "";
        public event Action<string> Log;
        public event Action<bool> RunningChanged;

        public bool IsRunning { get { return _running; } }

        private void Emit(string message)
        {
            Action<string> handler = Log;
            if (handler != null) handler(message);
        }

        public void Start()
        {
            lock (_sync)
            {
                if (_running) return;
                _running = true;
                _thread = new Thread(Run);
                _thread.IsBackground = true;
                _thread.Name = "AntiAFKPro-Engine";
                _thread.Start();
                Action<bool> changed = RunningChanged;
                if (changed != null) changed(true);
                Emit("Старт. Режим: " + (Backend == 0 ? "PostMessage (фон)" : "SendInput (активное окно)"));
                if (LmbMode == 2 && HoldLmb)
                {
                    Emit("Огонь: клавиша " + (char)FireKeyVk
                        + " — назначьте её второй клавишей огня в Fortnite (Настройки → Управление → Оружие).");
                }
                if (SpamAdEnabled)
                {
                    Emit("Спам A / D включён: A и D нажимаются по очереди каждые " + SpamIntervalMs + " мс.");
                }
            }
        }

        public void Stop()
        {
            Thread thread;
            lock (_sync)
            {
                if (!_running) return;
                _running = false;
                thread = _thread;
            }
            if (thread != null && thread.IsAlive) thread.Join(2500);
            ReleaseMouse();
            Action<bool> changed = RunningChanged;
            if (changed != null) changed(false);
            Emit("Остановлено. Ввод отпущен.");
        }

        private void ReleaseMouse()
        {
            if (!_mouseDown) return;
            _mouseDown = false;
            try
            {
                if (Backend == 0 && TargetHandle != IntPtr.Zero)
                {
                    PostMouse(Native.WM_LBUTTONUP, 0);
                }
                else
                {
                    Native.mouse_event(Native.MOUSEEVENTF_LEFTUP, 0, 0, 0, IntPtr.Zero);
                }
            }
            catch { }
        }

        private void Run()
        {
            while (_running)
            {
                FoundWindow w = GameWindow.Find();
                if (w == null || w.Handle == IntPtr.Zero)
                {
                    if (TargetHandle != IntPtr.Zero || TargetDescription.Length == 0)
                    {
                        TargetHandle = IntPtr.Zero;
                        TargetDescription = "";
                        Emit("Fortnite не найден. Жду запуска игры...");
                    }
                    Sleep(1000);
                    continue;
                }

                if (w.Handle != TargetHandle)
                {
                    TargetHandle = w.Handle;
                    TargetDescription = string.Format("{0}, hwnd=0x{1:X}", w.Process, w.Handle.ToInt64());
                    Emit("Цель: Fortnite" + (w.Minimized ? " [свёрнуто]" : ""));
                }

                EnsureGameRestored(w);

                DateTime now = DateTime.UtcNow;
                if (Backend == 0)
                {
                    PostModeStep(now);
                }
                else
                {
                    SendInputStep(now);
                }
                Sleep(10);
            }
        }

        private DateTime _lastJump = DateTime.MinValue;
        private DateTime _lastRefresh = DateTime.MinValue;
        private DateTime _lastImpulse = DateTime.MinValue;
        private DateTime _lastRestoreAttempt = DateTime.MinValue;
        private DateTime _lastSpam = DateTime.MinValue;
        private int _spamIndex;
        private bool _warnedMinimized;

        private int SpamHoldMs()
        {
            int hold = SpamIntervalMs / 2;
            if (hold > HoldMs) hold = HoldMs;
            if (hold < 8) hold = 8;
            return hold;
        }

        private void EnsureGameRestored(FoundWindow w)
        {
            bool iconic = Native.IsIconic(w.Handle);
            if (!iconic)
            {
                _warnedMinimized = false;
                return;
            }

            if (!PreventMinimize)
            {
                if (!_warnedMinimized)
                {
                    _warnedMinimized = true;
                    Emit("Игра свёрнута — ввод не работает. Разверните игру или включите «Не давать игре сворачиваться».");
                }
                return;
            }

            if ((DateTime.UtcNow - _lastRestoreAttempt).TotalMilliseconds < 1500) return;
            _lastRestoreAttempt = DateTime.UtcNow;

            IntPtr previous = Native.GetForegroundWindow();
            Native.ShowWindowAsync(w.Handle, Native.SW_RESTORE);
            Thread.Sleep(180);
            Native.SetWindowPos(w.Handle, Native.HWND_BOTTOM, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE);
            if (previous != IntPtr.Zero && previous != w.Handle)
            {
                Native.ForceForeground(previous);
            }
            Emit("Игра была свёрнута — развернул её в фоне, фокус вернул. Игра работает за другими окнами.");
        }

        private void PostModeStep(DateTime now)
        {
            if (HoldLmb)
            {
                if (LmbMode == 2)
                {
                    if ((now - _lastImpulse).TotalMilliseconds >= ImpulseMs)
                    {
                        PostKey(FireKeyVk, HoldMs);
                        _lastImpulse = now;
                    }
                }
                else if (LmbMode == 1)
                {
                    if ((now - _lastImpulse).TotalMilliseconds >= ImpulseMs)
                    {
                        PostMouseDown();
                        Sleep(15);
                        PostMouse(Native.WM_LBUTTONUP, 0);
                        _lastImpulse = now;
                    }
                }
                else
                {
                    if (!_mouseDown)
                    {
                        PostMouseDown();
                        _mouseDown = true;
                        _lastRefresh = now;
                    }
                    else if ((now - _lastRefresh).TotalMilliseconds >= RefreshMs)
                    {
                        PostMouseDown();
                        _lastRefresh = now;
                    }
                }
            }
            else if (_mouseDown)
            {
                ReleaseMouse();
            }

            if (JumpEnabled && (now - _lastJump).TotalSeconds >= JumpSeconds)
            {
                PostKey(Native.VK_SPACE, HoldMs);
                _lastJump = now;
                Emit("Прыжок (Space)");
            }

            if (SpamAdEnabled && (now - _lastSpam).TotalMilliseconds >= SpamIntervalMs)
            {
                uint vk = _spamIndex == 0 ? Native.VK_A : Native.VK_D;
                _spamIndex ^= 1;
                PostKey(vk, SpamHoldMs());
                _lastSpam = now;
            }
        }

        private void SendInputStep(DateTime now)
        {
            bool focused = Native.GetForegroundWindow() == TargetHandle;

            if (!focused)
            {
                if (_mouseDown)
                {
                    _mouseDown = false;
                    Native.mouse_event(Native.MOUSEEVENTF_LEFTUP, 0, 0, 0, IntPtr.Zero);
                    Emit("Игра не в фокусе — ввод приостановлен, ЛКМ отпущена.");
                }
                return;
            }

            if (HoldLmb)
            {
                if (LmbMode == 2)
                {
                    if ((now - _lastImpulse).TotalMilliseconds >= ImpulseMs)
                    {
                        SendKey(FireKeyVk, HoldMs);
                        _lastImpulse = now;
                    }
                }
                else if (LmbMode == 1)
                {
                    if ((now - _lastImpulse).TotalMilliseconds >= ImpulseMs)
                    {
                        Native.mouse_event(Native.MOUSEEVENTF_LEFTDOWN, 0, 0, 0, IntPtr.Zero);
                        Sleep(15);
                        Native.mouse_event(Native.MOUSEEVENTF_LEFTUP, 0, 0, 0, IntPtr.Zero);
                        _lastImpulse = now;
                    }
                }
                else if (!_mouseDown)
                {
                    Native.mouse_event(Native.MOUSEEVENTF_LEFTDOWN, 0, 0, 0, IntPtr.Zero);
                    _mouseDown = true;
                    Emit("ЛКМ зажата (SendInput).");
                }
            }
            else if (_mouseDown)
            {
                ReleaseMouse();
            }

            if (JumpEnabled && (now - _lastJump).TotalSeconds >= JumpSeconds)
            {
                SendKey(Native.VK_SPACE, HoldMs);
                _lastJump = now;
                Emit("Прыжок (Space)");
            }

            if (SpamAdEnabled && (now - _lastSpam).TotalMilliseconds >= SpamIntervalMs)
            {
                uint vk = _spamIndex == 0 ? Native.VK_A : Native.VK_D;
                _spamIndex ^= 1;
                SendKey(vk, SpamHoldMs());
                _lastSpam = now;
            }
        }

        private void SendKey(uint vk, int holdMs)
        {
            byte scan = (byte)Native.MapVirtualKey(vk, 0);
            Native.keybd_event((byte)vk, scan, 0, IntPtr.Zero);
            Sleep(Math.Max(10, holdMs));
            Native.keybd_event((byte)vk, scan, Native.KEYEVENTF_KEYUP, IntPtr.Zero);
        }

        private void PostMouseDown()
        {
            PostMouse(Native.WM_LBUTTONDOWN, Native.MK_LBUTTON);
        }

        private void PostMouse(uint message, int buttons)
        {
            IntPtr hwnd = TargetHandle;
            if (hwnd == IntPtr.Zero) return;
            Native.RECT rc;
            int x = 0;
            int y = 0;
            if (Native.GetClientRect(hwnd, out rc))
            {
                x = Math.Max(1, (rc.Right - rc.Left) / 2);
                y = Math.Max(1, (rc.Bottom - rc.Top) / 2);
            }
            IntPtr lParam = (IntPtr)((y << 16) | (x & 0xFFFF));
            Native.PostMessage(hwnd, message, (IntPtr)buttons, lParam);
        }

        private void PostKey(uint vk, int holdMs)
        {
            IntPtr hwnd = TargetHandle;
            if (hwnd == IntPtr.Zero) return;
            uint scan = Native.MapVirtualKey(vk, 0);
            IntPtr down = (IntPtr)(1 | ((int)scan << 16));
            IntPtr up = (IntPtr)(unchecked((int)0xC0000000) | 1 | ((int)scan << 16));
            Native.PostMessage(hwnd, Native.WM_KEYDOWN, (IntPtr)vk, down);
            Sleep(Math.Max(8, holdMs));
            Native.PostMessage(hwnd, Native.WM_KEYUP, (IntPtr)vk, up);
        }

        private void Sleep(int ms)
        {
            int left = ms;
            while (left > 0 && _running)
            {
                int chunk = Math.Min(50, left);
                Thread.Sleep(chunk);
                left -= chunk;
            }
        }
    }
    internal sealed class MainForm : Form
    {
        private const int HotkeyToggle = 0x4AF1;
        private const int HotkeyStop = 0x4AF2;

        private readonly MacroEngine _engine = new MacroEngine();
        private readonly NotifyIcon _tray;
        private readonly AuroraPanel _aurora;
        private readonly ToggleSwitch _tglLmb;
        private readonly ToggleSwitch _tglJump;
        private readonly ToggleSwitch _tglSpam;
        private readonly ToggleSwitch _tglKeepAlive;
        private readonly DarkSelect _cmbLmbMode;
        private readonly DarkSelect _cmbFireKey;
        private readonly DarkSelect _cmbBackend;
        private readonly DarkNumeric _numImpulse;
        private readonly DarkNumeric _numJump;
        private readonly DarkNumeric _numHold;
        private readonly DarkNumeric _numSpam;
        private readonly ModernButton _btnStart;
        private readonly ModernButton _btnStop;
        private readonly LogView _log;
        private readonly StatusPill _status;
        private readonly LogoMark _logoMark;
        private readonly System.Windows.Forms.Timer _statusTimer;
        private readonly System.Windows.Forms.Timer _fadeTimer;
        private DateTime _startedAt;
        private bool _reallyClosing;

        public MainForm()
        {
            Text = "AntiAFK Pro";
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(640, 816);
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 9f);
            DoubleBuffered = true;
            Icon = LoadAppIcon();
            Opacity = 0;

            _aurora = new AuroraPanel();
            _aurora.Bounds = new Rectangle(0, 0, ClientSize.Width, ClientSize.Height);
            Controls.Add(_aurora);
            Native.BeginDrag(this);
            Native.BeginDrag(_aurora);

            // ---------- header ----------
            _logoMark = new LogoMark();
            _logoMark.Location = new Point(20, 14);
            _logoMark.Size = new Size(44, 44);
            _aurora.Controls.Add(_logoMark);
            Native.BeginDrag(_logoMark);

            Label lblTitle = MakeHeaderLabel("AntiAFK Pro", 78, 12, 13f, FontStyle.Bold, Theme.Text);
            Native.BeginDrag(lblTitle);

            Label lblSub = MakeHeaderLabel("Fortnite · авто-макросы", 79, 37, 8.2f, FontStyle.Regular, Theme.Muted);
            Native.BeginDrag(lblSub);

            _status = new StatusPill();
            _status.Location = new Point(318, 23);
            _status.Size = new Size(212, 32);
            _aurora.Controls.Add(_status);

            WindowGlyph minimize = new WindowGlyph(WindowGlyph.GlyphKind.Minimize);
            minimize.Location = new Point(556, 26);
            minimize.Click += delegate { WindowState = FormWindowState.Minimized; };
            _aurora.Controls.Add(minimize);

            WindowGlyph close = new WindowGlyph(WindowGlyph.GlyphKind.Close);
            close.Location = new Point(590, 26);
            close.Click += delegate { Close(); };
            _aurora.Controls.Add(close);

            Panel rule = new Panel();
            rule.Location = new Point(20, 78);
            rule.Size = new Size(600, 1);
            rule.BackColor = Color.FromArgb(27, 27, 36);
            _aurora.Controls.Add(rule);

            // ---------- card: macros ----------
            CardPanel card1 = new CardPanel();
            card1.Location = new Point(20, 90);
            card1.Size = new Size(600, 212);
            _aurora.Controls.Add(card1);
            Native.BeginDrag(card1);

            AddCardTitle(card1, "Макросы", 22, 15);

            AddCardText(card1, "Авто-огонь", 36, 50, Theme.Text, 10f, FontStyle.Regular);
            AddCardText(card1, "Стрельба по таймеру", 36, 70, Theme.Muted, 8f, FontStyle.Regular);
            _tglLmb = MakeToggle(card1, 532, 57);
            _tglLmb.Checked = true;
            _tglLmb.CheckedChanged += delegate { UpdateEnabledState(); };

            AddDivider(card1, 36, 96, 532);

            AddCardText(card1, "Прыжок", 36, 106, Theme.Text, 10f, FontStyle.Regular);
            AddCardText(card1, "Пробел по таймеру", 36, 126, Theme.Muted, 8f, FontStyle.Regular);
            _tglJump = MakeToggle(card1, 532, 113);
            _tglJump.Checked = true;
            _tglJump.CheckedChanged += delegate { UpdateEnabledState(); };

            AddDivider(card1, 36, 152, 532);

            AddCardText(card1, "Спам A / D", 36, 162, Theme.Text, 10f, FontStyle.Regular);
            AddCardText(card1, "Быстрое нажатие A и D по очереди", 36, 182, Theme.Muted, 8f, FontStyle.Regular);
            _tglSpam = MakeToggle(card1, 532, 169);
            _tglSpam.CheckedChanged += delegate { UpdateEnabledState(); };

            // ---------- card: settings ----------
            CardPanel card2 = new CardPanel();
            card2.Location = new Point(20, 312);
            card2.Size = new Size(600, 280);
            _aurora.Controls.Add(card2);
            Native.BeginDrag(card2);

            AddCardTitle(card2, "Параметры", 22, 15);

            AddCardText(card2, "Режим огня", 36, 52, Theme.Muted, 8.5f, FontStyle.Regular);
            _cmbLmbMode = new DarkSelect();
            _cmbLmbMode.Items.Add("Удержание ЛКМ");
            _cmbLmbMode.Items.Add("Импульсы ЛКМ");
            _cmbLmbMode.Items.Add("Клавиша клавиатуры");
            _cmbLmbMode.SelectedIndex = 0;
            _cmbLmbMode.Location = new Point(308, 46);
            _cmbLmbMode.Size = new Size(278, 26);
            _cmbLmbMode.SelectedIndexChanged += delegate { UpdateEnabledState(); };
            card2.Controls.Add(_cmbLmbMode);

            _cmbFireKey = new DarkSelect();
            string[] fireKeys = new string[] { "K", "J", "L", "U", "I", "O", "P", "N", "M", "H" };
            for (int i = 0; i < fireKeys.Length; i++) _cmbFireKey.Items.Add(fireKeys[i]);
            _cmbFireKey.SelectedIndex = 0;
            _cmbFireKey.Location = new Point(494, 46);
            _cmbFireKey.Size = new Size(92, 26);
            _cmbFireKey.Visible = false;
            _cmbFireKey.SelectedIndexChanged += delegate { UpdateEnabledState(); };
            card2.Controls.Add(_cmbFireKey);

            AddCardText(card2, "Интервал огня", 36, 84, Theme.Muted, 8.5f, FontStyle.Regular);
            _numImpulse = MakeNumeric(card2, 308, 78, 116, 20, 5000, 100, 10);
            AddCardText(card2, "мс", 432, 84, Theme.Dim, 8f, FontStyle.Regular);

            AddCardText(card2, "Прыжок каждые", 36, 116, Theme.Muted, 8.5f, FontStyle.Regular);
            _numJump = MakeNumeric(card2, 308, 110, 116, 1, 3600, 10, 1);
            AddCardText(card2, "сек", 432, 116, Theme.Dim, 8f, FontStyle.Regular);

            AddCardText(card2, "Удержание клавиши", 36, 148, Theme.Muted, 8.5f, FontStyle.Regular);
            _numHold = MakeNumeric(card2, 308, 142, 116, 10, 2000, 50, 10);
            AddCardText(card2, "мс", 432, 148, Theme.Dim, 8f, FontStyle.Regular);

            AddCardText(card2, "Спам A / D каждые", 36, 180, Theme.Muted, 8.5f, FontStyle.Regular);
            _numSpam = MakeNumeric(card2, 308, 174, 116, 20, 1000, 40, 10);
            AddCardText(card2, "мс", 432, 180, Theme.Dim, 8f, FontStyle.Regular);

            AddCardText(card2, "Способ ввода", 36, 212, Theme.Muted, 8.5f, FontStyle.Regular);
            _cmbBackend = new DarkSelect();
            _cmbBackend.Items.Add("PostMessage — игра за другими окнами");
            _cmbBackend.Items.Add("SendInput — игра в фокусе");
            _cmbBackend.SelectedIndex = 0;
            _cmbBackend.Location = new Point(308, 206);
            _cmbBackend.Size = new Size(278, 26);
            card2.Controls.Add(_cmbBackend);

            AddCardText(card2, "Не давать игре сворачиваться", 36, 244, Theme.Muted, 8.5f, FontStyle.Regular);
            _tglKeepAlive = MakeToggle(card2, 532, 238);
            _tglKeepAlive.Checked = true;
            _tglKeepAlive.CheckedChanged += delegate { UpdateEnabledState(); };

            // ---------- actions ----------
            _btnStart = new ModernButton();
            _btnStart.Text = "СТАРТ · F8";
            _btnStart.Style = ModernButton.ButtonStyle.Primary;
            _btnStart.Glyph = ModernButton.ButtonGlyph.Play;
            _btnStart.Location = new Point(20, 604);
            _btnStart.Size = new Size(372, 50);
            _btnStart.Click += delegate { StartEngine(); };
            _aurora.Controls.Add(_btnStart);

            _btnStop = new ModernButton();
            _btnStop.Text = "СТОП · F9";
            _btnStop.Style = ModernButton.ButtonStyle.Secondary;
            _btnStop.Glyph = ModernButton.ButtonGlyph.Stop;
            _btnStop.Location = new Point(404, 604);
            _btnStop.Size = new Size(216, 50);
            _btnStop.Click += delegate { StopEngine(); };
            _aurora.Controls.Add(_btnStop);

            Label hint = MakeHeaderLabel("F8 — старт / стоп   ·   F9 — аварийный стоп   ·   окно перетаскивается за свободную область",
                22, 662, 8f, FontStyle.Regular, Theme.Dim);
            Native.BeginDrag(hint);

            // ---------- log ----------
            CardPanel logCard = new CardPanel();
            logCard.Location = new Point(20, 683);
            logCard.Size = new Size(600, 116);
            logCard.FillColor = Theme.LogBack;
            logCard.BorderColor = Theme.CardBorder;
            _aurora.Controls.Add(logCard);
            Native.BeginDrag(logCard);

            Label logTitle = new Label();
            logTitle.Text = "Журнал";
            logTitle.Location = new Point(16, 11);
            logTitle.AutoSize = true;
            logTitle.ForeColor = Theme.Muted;
            logTitle.BackColor = Theme.LogBack;
            logTitle.Font = new Font("Segoe UI Semibold", 8.5f);
            logCard.Controls.Add(logTitle);
            Native.BeginDrag(logTitle);

            _log = new LogView();
            _log.Location = new Point(16, 32);
            _log.Size = new Size(568, 72);
            logCard.Controls.Add(_log);

            _engine.Log += delegate(string message) { AppendLog(message); };
            _engine.RunningChanged += delegate(bool running)
            {
                if (IsHandleCreated && !IsDisposed)
                {
                    try { BeginInvoke((Action)delegate { UpdateEnabledState(); RefreshStatus(); }); }
                    catch { }
                }
            };

            _tray = new NotifyIcon();
            _tray.Icon = LoadAppIcon();
            _tray.Text = "AntiAFK Pro";
            _tray.Visible = true;
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.BackColor = Theme.Input;
            menu.ForeColor = Theme.Text;
            menu.ShowImageMargin = false;
            menu.Padding = new Padding(6);
            menu.Renderer = new DarkMenuRenderer();
            menu.Items.Add("Показать", null, delegate { RestoreFromTray(); });
            menu.Items.Add("Старт (F8)", null, delegate { StartEngine(); });
            menu.Items.Add("Стоп (F9)", null, delegate { StopEngine(); });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Выход", null, delegate { _reallyClosing = true; Close(); });
            _tray.ContextMenuStrip = menu;
            _tray.DoubleClick += delegate { RestoreFromTray(); };

            _statusTimer = new System.Windows.Forms.Timer();
            _statusTimer.Interval = 1000;
            _statusTimer.Tick += delegate { RefreshStatus(); };
            _statusTimer.Start();

            _fadeTimer = new System.Windows.Forms.Timer();
            _fadeTimer.Interval = 16;
            _fadeTimer.Tick += delegate { FadeTick(); };

            LoadSettings();
            UpdateEnabledState();
            RefreshStatus();
        }
        private Label MakeHeaderLabel(string text, int x, int y, float size, FontStyle style, Color color)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.Font = style == FontStyle.Bold
                ? new Font("Segoe UI Semibold", size)
                : new Font("Segoe UI", size, style);
            _aurora.Controls.Add(label);
            return label;
        }

        private static void AddCardTitle(CardPanel card, string text, int x, int y)
        {
            Panel bar = new Panel();
            bar.BackColor = Theme.Accent;
            bar.Location = new Point(x, y + 4);
            bar.Size = new Size(3, 13);
            card.Controls.Add(bar);

            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x + 12, y);
            label.AutoSize = true;
            label.ForeColor = Theme.Text;
            label.BackColor = Theme.Card;
            label.Font = new Font("Segoe UI Semibold", 10.5f);
            card.Controls.Add(label);
            Native.BeginDrag(label);
        }

        private static Label AddCardText(Control card, string text, int x, int y, Color color, float size, FontStyle style)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.ForeColor = color;
            label.BackColor = Theme.Card;
            label.Font = new Font("Segoe UI", size, style);
            card.Controls.Add(label);
            Native.BeginDrag(label);
            return label;
        }

        private static void AddDivider(Control card, int x, int y, int width)
        {
            Panel line = new Panel();
            line.Location = new Point(x, y);
            line.Size = new Size(width, 1);
            line.BackColor = Theme.Divider;
            card.Controls.Add(line);
        }

        private static ToggleSwitch MakeToggle(Control card, int x, int y)
        {
            ToggleSwitch toggle = new ToggleSwitch();
            toggle.Location = new Point(x, y);
            toggle.BackColor = Theme.Card;
            card.Controls.Add(toggle);
            return toggle;
        }

        private static DarkNumeric MakeNumeric(Control card, int x, int y, int width,
            int min, int max, int value, int increment)
        {
            DarkNumeric box = new DarkNumeric();
            box.Minimum = min;
            box.Maximum = max;
            box.Value = value;
            box.Increment = increment;
            box.Location = new Point(x, y);
            box.Size = new Size(width, 26);
            card.Controls.Add(box);
            return box;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            FadeIn();
            AppendLog("Готово. Цель: Fortnite. Нажмите СТАРТ (F8).");
            AppendLog("Спам A / D: включите переключатель — клавиши A и D нажимаются по очереди.");
            AppendLog("Совет: для фонового огня назначьте K второй клавишей огня в Fortnite.");
        }

        private void FadeIn()
        {
            Opacity = 0;
            _fadeTimer.Start();
        }

        private void FadeTick()
        {
            double next = Opacity + 0.10;
            if (next >= 1.0)
            {
                Opacity = 1.0;
                _fadeTimer.Stop();
            }
            else
            {
                Opacity = next;
            }
        }

        private static Icon LoadAppIcon()
        {
            try
            {
                Icon icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (icon != null) return icon;
            }
            catch { }
            return SystemIcons.Application;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.RegisterHotKey(Handle, HotkeyToggle, Native.MOD_NOREPEAT, (int)Keys.F8);
            Native.RegisterHotKey(Handle, HotkeyStop, Native.MOD_NOREPEAT, (int)Keys.F9);

            int dark = 1;
            if (Native.DwmSetWindowAttribute(Handle, 20, ref dark, sizeof(int)) != 0)
            {
                Native.DwmSetWindowAttribute(Handle, 19, ref dark, sizeof(int));
            }
            int round = 2;
            Native.DwmSetWindowAttribute(Handle, 33, ref round, sizeof(int));
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            Native.UnregisterHotKey(Handle, HotkeyToggle);
            Native.UnregisterHotKey(Handle, HotkeyStop);
            base.OnHandleDestroyed(e);
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            _aurora.SetLive(true);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            _aurora.SetLive(false);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == (int)Native.WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == HotkeyToggle)
                {
                    if (_engine.IsRunning) StopEngine(); else StartEngine();
                }
                else if (id == HotkeyStop)
                {
                    StopEngine();
                }
                return;
            }
            base.WndProc(ref m);
        }

        private void RefreshStatus()
        {
            if (_engine.IsRunning)
            {
                TimeSpan elapsed = DateTime.UtcNow - _startedAt;
                _status.SetStatus(string.Format("Работает · {0:00}:{1:00}", (int)elapsed.TotalMinutes, elapsed.Seconds),
                    Theme.Good, true, Theme.Text);
                return;
            }

            FoundWindow w = GameWindow.Find();
            if (w != null)
            {
                if (w.Minimized)
                {
                    _status.SetStatus(_tglKeepAlive.Checked ? "Fortnite свёрнут" : "Fortnite свёрнут · нет ввода",
                        Theme.Warn, false, Theme.Muted);
                    return;
                }
                _status.SetStatus("Fortnite готов", Color.FromArgb(215, 215, 230), false, Theme.Text);
            }
            else
            {
                _status.SetStatus("Fortnite не запущен", Theme.Dim, false, Theme.Muted);
            }
        }

        private void StartEngine()
        {
            if (_engine.IsRunning) return;
            _engine.Backend = _cmbBackend.SelectedIndex == 1 ? 1 : 0;
            _engine.HoldLmb = _tglLmb.Checked;
            _engine.LmbMode = _cmbLmbMode.SelectedIndex;
            string fireKey = _cmbFireKey.SelectedItem;
            _engine.FireKeyVk = fireKey != null && fireKey.Length > 0 ? (uint)fireKey[0] : (uint)'K';
            _engine.ImpulseMs = (int)_numImpulse.Value;
            _engine.HoldMs = (int)_numHold.Value;
            _engine.JumpEnabled = _tglJump.Checked;
            _engine.JumpSeconds = (int)_numJump.Value;
            _engine.PreventMinimize = _tglKeepAlive.Checked;
            _engine.SpamAdEnabled = _tglSpam.Checked;
            _engine.SpamIntervalMs = (int)_numSpam.Value;
            SaveSettings();
            _startedAt = DateTime.UtcNow;
            _engine.Start();
            UpdateEnabledState();
            RefreshStatus();
        }

        private void StopEngine()
        {
            _engine.Stop();
            UpdateEnabledState();
            RefreshStatus();
        }

        private void UpdateEnabledState()
        {
            bool running = _engine.IsRunning;
            _btnStart.Enabled = !running;
            _btnStop.Enabled = true;
            _tglLmb.Enabled = !running;
            _tglJump.Enabled = !running;
            _tglSpam.Enabled = !running;
            _numJump.Enabled = !running && _tglJump.Checked;
            _numHold.Enabled = !running;
            _numSpam.Enabled = !running && _tglSpam.Checked;
            _cmbLmbMode.Enabled = !running && _tglLmb.Checked;

            bool keyMode = _cmbLmbMode.SelectedIndex == 2;
            _cmbLmbMode.Width = keyMode ? 176 : 278;
            _cmbFireKey.Visible = keyMode;
            _cmbFireKey.Enabled = !running && _tglLmb.Checked && keyMode;
            _numImpulse.Enabled = !running && _tglLmb.Checked && _cmbLmbMode.SelectedIndex != 0;
            _cmbBackend.Enabled = !running;
            _tglKeepAlive.Enabled = !running;
        }

        private void AppendLog(string message)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try { BeginInvoke((Action)delegate { AppendLog(message); }); }
                catch { }
                return;
            }
            _log.Add(message);
        }

        private void RestoreFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
            FadeIn();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (WindowState == FormWindowState.Minimized)
            {
                Hide();
                _tray.ShowBalloonTip(1500, "AntiAFK Pro", "Свёрнуто в трей. F8 — старт/стоп.", ToolTipIcon.Info);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_reallyClosing && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                WindowState = FormWindowState.Minimized;
                return;
            }
            _engine.Stop();
            _statusTimer.Stop();
            _fadeTimer.Stop();
            _tray.Visible = false;
            _tray.Dispose();
            base.OnFormClosing(e);
        }

        private string SettingsPath
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AntiAFK-Pro");
                Directory.CreateDirectory(dir);
                return Path.Combine(dir, "settings.ini");
            }
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (string raw in File.ReadAllLines(SettingsPath))
                    {
                        int idx = raw.IndexOf('=');
                        if (idx <= 0) continue;
                        map[raw.Substring(0, idx).Trim()] = raw.Substring(idx + 1).Trim();
                    }
                    string v;
                    if (map.TryGetValue("backend", out v)) _cmbBackend.SelectedIndex = v == "1" ? 1 : 0;
                    if (map.TryGetValue("lmb", out v)) _tglLmb.Checked = v == "1";
                    if (map.TryGetValue("lmbmode", out v))
                    {
                        int mode;
                        if (int.TryParse(v, out mode)) _cmbLmbMode.SelectedIndex = Math.Max(0, Math.Min(2, mode));
                    }
                    if (map.TryGetValue("firekey", out v) && v.Length > 0)
                    {
                        int ki = _cmbFireKey.Items.IndexOf(v.Substring(0, 1).ToUpperInvariant());
                        if (ki >= 0) _cmbFireKey.SelectedIndex = ki;
                    }
                    if (map.TryGetValue("impulse", out v)) SetNumeric(_numImpulse, v);
                    if (map.TryGetValue("hold", out v)) SetNumeric(_numHold, v);
                    if (map.TryGetValue("jump", out v)) _tglJump.Checked = v == "1";
                    if (map.TryGetValue("jumpsec", out v)) SetNumeric(_numJump, v);
                    if (map.TryGetValue("spam", out v)) _tglSpam.Checked = v == "1";
                    if (map.TryGetValue("spamint", out v)) SetNumeric(_numSpam, v);
                    if (map.TryGetValue("keepalive", out v)) _tglKeepAlive.Checked = v == "1";
                }
            }
            catch { }
        }

        private void SaveSettings()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("backend=" + (_cmbBackend.SelectedIndex == 1 ? 1 : 0));
                sb.AppendLine("lmb=" + (_tglLmb.Checked ? 1 : 0));
                sb.AppendLine("lmbmode=" + _cmbLmbMode.SelectedIndex);
                sb.AppendLine("firekey=" + _cmbFireKey.SelectedItem);
                sb.AppendLine("impulse=" + _numImpulse.Value);
                sb.AppendLine("hold=" + _numHold.Value);
                sb.AppendLine("jump=" + (_tglJump.Checked ? 1 : 0));
                sb.AppendLine("jumpsec=" + _numJump.Value);
                sb.AppendLine("spam=" + (_tglSpam.Checked ? 1 : 0));
                sb.AppendLine("spamint=" + _numSpam.Value);
                sb.AppendLine("keepalive=" + (_tglKeepAlive.Checked ? 1 : 0));
                File.WriteAllText(SettingsPath, sb.ToString());
            }
            catch { }
        }

        private static void SetNumeric(DarkNumeric box, string value)
        {
            decimal d;
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out d))
            {
                if (d < box.Minimum) d = box.Minimum;
                if (d > box.Maximum) d = box.Maximum;
                box.Value = d;
            }
        }

    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--selftest")
            {
                RunSelfTest();
                return;
            }

            bool created;
            using (Mutex mutex = new Mutex(true, "AntiAFKPro-SingleInstance-9E1C", out created))
            {
                if (!created)
                {
                    MessageBox.Show("AntiAFK Pro уже запущен.", "AntiAFK Pro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
        }

        private static void RunSelfTest()
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                FoundWindow w = GameWindow.Find();
                sb.AppendLine("process=" + GameWindow.ProcessName + ".exe");
                if (w == null)
                {
                    sb.AppendLine("RESULT=window_not_found");
                }
                else
                {
                    sb.AppendLine("RESULT=window_found");
                    sb.AppendLine("hwnd=0x" + w.Handle.ToInt64().ToString("X"));
                    sb.AppendLine("title=" + w.Title);
                    sb.AppendLine("proc=" + w.Process);
                    sb.AppendLine("visible=" + w.Visible);
                    sb.AppendLine("minimized=" + w.Minimized);
                    sb.AppendLine("client=" + w.ClientWidth + "x" + w.ClientHeight);
                    bool posted = Native.PostMessage(w.Handle, Native.WM_NULL, IntPtr.Zero, IntPtr.Zero);
                    sb.AppendLine("postMessage_null=" + posted);
                    sb.AppendLine("space_scan_code=" + Native.MapVirtualKey(Native.VK_SPACE, 0));
                    sb.AppendLine("a_scan_code=" + Native.MapVirtualKey(Native.VK_A, 0));
                    sb.AppendLine("d_scan_code=" + Native.MapVirtualKey(Native.VK_D, 0));
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("RESULT=error");
                sb.AppendLine(ex.ToString());
            }

            File.WriteAllText(Path.Combine(Path.GetTempPath(), "antiafkpro-selftest.log"), sb.ToString());
        }
    }
}
