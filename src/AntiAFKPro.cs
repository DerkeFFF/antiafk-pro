using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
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
        public static readonly Color Background = Color.FromArgb(0, 0, 0);
        public static readonly Color Card = Color.FromArgb(12, 12, 12);
        public static readonly Color CardBorder = Color.FromArgb(34, 34, 34);
        public static readonly Color Input = Color.FromArgb(20, 20, 20);
        public static readonly Color InputBorder = Color.FromArgb(42, 42, 42);
        public static readonly Color Hover = Color.FromArgb(30, 30, 30);
        public static readonly Color Text = Color.FromArgb(242, 242, 242);
        public static readonly Color Muted = Color.FromArgb(140, 140, 140);
        public static readonly Color Dim = Color.FromArgb(92, 92, 92);
        public static readonly Color White = Color.FromArgb(245, 245, 245);
        public static readonly Color WhiteHover = Color.FromArgb(255, 255, 255);
        public static readonly Color LogBack = Color.FromArgb(8, 8, 8);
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
    }

    internal sealed class ModernButton : Control
    {
        public enum ButtonStyle
        {
            Primary,
            Secondary
        }

        private ButtonStyle _style;
        private bool _hover;
        private bool _pressed;
        private float _anim;
        private readonly System.Windows.Forms.Timer _timer;

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI Semibold", 10f);
            Cursor = Cursors.Hand;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 20;
            _timer.Tick += delegate { Animate(); };
        }

        public ButtonStyle Style
        {
            get { return _style; }
            set { _style = value; Invalidate(); }
        }

        private void Animate()
        {
            float target = _hover ? 1f : 0f;
            _anim += (target - _anim) * 0.3f;
            if (Math.Abs(target - _anim) < 0.02f)
            {
                _anim = target;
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
            if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _pressed = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _hover = false;
            _anim = 0f;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            Color baseColor;
            Color hoverColor;
            Color textColor;

            if (_style == ButtonStyle.Primary)
            {
                baseColor = Theme.White;
                hoverColor = Theme.WhiteHover;
                textColor = Color.FromArgb(10, 10, 10);
            }
            else
            {
                baseColor = Theme.Card;
                hoverColor = Theme.Hover;
                textColor = Theme.Text;
            }

            Color fill = Draw.Lerp(baseColor, hoverColor, _anim);
            if (_pressed) fill = Draw.Lerp(fill, Color.Black, 0.12f);
            if (!Enabled)
            {
                fill = Color.FromArgb(18, 18, 18);
                textColor = Theme.Dim;
            }

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = Math.Min(rect.Height / 2, 26);
            using (GraphicsPath path = Draw.Rounded(rect, radius))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }
                if (_style == ButtonStyle.Secondary || !Enabled)
                {
                    using (Pen pen = new Pen(Enabled ? Theme.InputBorder : Theme.CardBorder, 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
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
            Size = new Size(44, 24);
            BackColor = Theme.Card;
            Cursor = Cursors.Hand;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 20;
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
            _pos += (target - _pos) * 0.35f;
            if (Math.Abs(target - _pos) < 0.02f)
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

            int height = Height;
            int width = Width;
            int knob = height - 10;
            Rectangle track = new Rectangle(0, 5, width - 1, height - 11);

            Color off = Enabled ? Color.FromArgb(26, 26, 26) : Color.FromArgb(18, 18, 18);
            Color on = Enabled ? Theme.White : Theme.Dim;
            Color trackColor = Draw.Lerp(off, on, _pos);

            using (GraphicsPath path = Draw.Rounded(track, track.Height / 2))
            {
                using (SolidBrush brush = new SolidBrush(trackColor))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(_checked ? trackColor : Theme.InputBorder, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }

            float x = 3f + _pos * (width - knob - 6);
            Color knobColor = _checked ? Color.FromArgb(8, 8, 8) : Color.FromArgb(120, 120, 120);
            if (!Enabled) knobColor = Theme.Dim;
            using (SolidBrush brush = new SolidBrush(knobColor))
            {
                g.FillEllipse(brush, x, 5, knob, knob);
            }
        }
    }

    internal sealed class PulseDot : Control
    {
        private bool _active;
        private Color _color = Theme.Dim;
        private float _phase;
        private readonly System.Windows.Forms.Timer _timer;

        public PulseDot()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(12, 12);
            BackColor = Theme.Card;
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 50;
            _timer.Tick += delegate
            {
                _phase += 0.2f;
                if (_phase > 628f) _phase = 0f;
                Invalidate();
            };
        }

        public bool Active
        {
            get { return _active; }
            set
            {
                if (_active == value) return;
                _active = value;
                if (value) _timer.Start(); else _timer.Stop();
                Invalidate();
            }
        }

        public Color DotColor
        {
            get { return _color; }
            set { _color = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            float pulse = _active ? (float)(0.5 + 0.5 * Math.Sin(_phase)) : 0f;
            if (_active)
            {
                int ring = (int)(4 + pulse * 2);
                using (SolidBrush halo = new SolidBrush(Color.FromArgb(50, _color)))
                {
                    g.FillEllipse(halo, 6 - ring, 6 - ring, ring * 2, ring * 2);
                }
            }
            using (SolidBrush brush = new SolidBrush(_color))
            {
                g.FillEllipse(brush, 3, 3, 6, 6);
            }
        }
    }

    internal sealed class CardPanel : Panel
    {
        public int Radius = 16;
        public Color FillColor = Theme.Card;
        public Color BorderColor = Theme.CardBorder;

        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Background;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Draw.Rounded(rect, Radius))
            {
                using (SolidBrush brush = new SolidBrush(FillColor))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(BorderColor, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }
        }
    }

    internal sealed class SpinArrow : Control
    {
        private readonly bool _up;

        public SpinArrow(bool up)
        {
            _up = up;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Input;
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            Color color = Enabled ? Color.FromArgb(170, 170, 170) : Theme.Dim;
            int cx = Width / 2;
            int cy = Height / 2;
            Point[] points;
            if (_up)
            {
                points = new Point[] { new Point(cx - 3, cy + 2), new Point(cx + 3, cy + 2), new Point(cx, cy - 3) };
            }
            else
            {
                points = new Point[] { new Point(cx - 3, cy - 2), new Point(cx + 3, cy - 2), new Point(cx, cy + 3) };
            }
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillPolygon(brush, points);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            BackColor = Theme.Hover;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            BackColor = Theme.Input;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }
    }

    internal sealed class DarkNumeric : Control
    {
        private readonly TextBox _box;
        private readonly SpinArrow _up;
        private readonly SpinArrow _down;
        private decimal _min;
        private decimal _max = 100;
        private decimal _value;
        private decimal _increment = 1;
        private bool _suppress;

        public event EventHandler ValueChanged;

        public DarkNumeric()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Input;
            Height = 26;

            _box = new TextBox();
            _box.BorderStyle = BorderStyle.None;
            _box.BackColor = Theme.Input;
            _box.ForeColor = Theme.Text;
            _box.Font = new Font("Segoe UI", 9f);
            _box.TextAlign = HorizontalAlignment.Left;
            _box.KeyDown += OnBoxKeyDown;
            _box.Leave += delegate { Commit(true); };
            _box.TextChanged += delegate { if (!_suppress) Commit(false); };
            _box.GotFocus += delegate { Invalidate(); };
            _box.LostFocus += delegate { Invalidate(); };
            Controls.Add(_box);

            _up = CreateSpin(true);
            _down = CreateSpin(false);
            Controls.Add(_up);
            Controls.Add(_down);
            _up.Click += delegate { Value = Value + Increment; };
            _down.Click += delegate { Value = Value - Increment; };
            UpdateText();
        }

        private static SpinArrow CreateSpin(bool up)
        {
            SpinArrow b = new SpinArrow(up);
            return b;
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
            int spinWidth = 20;
            int inner = Height - 2;
            _box.Bounds = new Rectangle(8, (Height - _box.PreferredHeight) / 2,
                Math.Max(10, Width - spinWidth - 12), _box.PreferredHeight);
            _up.Bounds = new Rectangle(Width - spinWidth - 1, 1, spinWidth, inner / 2);
            _down.Bounds = new Rectangle(Width - spinWidth - 1, 1 + inner / 2, spinWidth, inner - inner / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Color border = _box.Focused ? Color.FromArgb(200, 200, 200) : Theme.InputBorder;
            using (Pen pen = new Pen(border, 1f))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            _box.Enabled = Enabled;
            _up.Enabled = Enabled;
            _down.Enabled = Enabled;
            _box.ForeColor = Enabled ? Theme.Text : Theme.Dim;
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

        public event EventHandler SelectedIndexChanged;

        public DarkSelect()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Input;
            ForeColor = Theme.Text;
            Height = 26;
            Cursor = Cursors.Hand;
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
            using (SolidBrush brush = new SolidBrush(Theme.Input)) g.FillRectangle(brush, ClientRectangle);
            Color border = _open ? Color.FromArgb(200, 200, 200) : Theme.InputBorder;
            using (Pen pen = new Pen(border, 1f)) g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            TextRenderer.DrawText(g, SelectedItem ?? "", Font, new Rectangle(10, 0, Width - 36, Height),
                Enabled ? Theme.Text : Theme.Dim,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, "▾", Font, new Rectangle(Width - 26, 0, 18, Height),
                Enabled ? Theme.Muted : Theme.Dim,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled || _items.Count == 0) return;

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.BackColor = Theme.Input;
            menu.ForeColor = Theme.Text;
            menu.ShowImageMargin = false;
            menu.Renderer = new DarkMenuRenderer();
            menu.Closed += delegate { _open = false; Invalidate(); };
            for (int i = 0; i < _items.Count; i++)
            {
                int index = i;
                ToolStripMenuItem item = new ToolStripMenuItem(_items[i]);
                item.Click += delegate { SelectedIndex = index; };
                menu.Items.Add(item);
            }
            _open = true;
            Invalidate();
            menu.Show(this, new Point(0, Height));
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
            using (SolidBrush brush = new SolidBrush(Theme.Input))
            {
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Color color = e.Item.Selected ? Theme.Hover : Theme.Input;
            using (SolidBrush brush = new SolidBrush(color))
            {
                e.Graphics.FillRectangle(brush, new Rectangle(Point.Empty, e.Item.Size));
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = Theme.Text;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen pen = new Pen(Theme.InputBorder))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (Pen pen = new Pen(Theme.InputBorder))
            {
                int y = e.Item.Height / 2;
                e.Graphics.DrawLine(pen, 4, y, e.Item.Width - 4, y);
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
        public const int MOD_NOREPEAT = 0x4000;

        public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const uint MOUSEEVENTF_LEFTUP = 0x0004;
        public const uint KEYEVENTF_KEYUP = 0x0002;

        public const int SW_RESTORE = 9;
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;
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

        public static void ForceForeground(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero) return;
            keybd_event(0x12, 0, 0, IntPtr.Zero);
            Thread.Sleep(40);
            SetForegroundWindow(hWnd);
            Thread.Sleep(40);
            keybd_event(0x12, 0, 2, IntPtr.Zero);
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
                Sleep(15);
            }
        }

        private DateTime _lastJump = DateTime.MinValue;
        private DateTime _lastRefresh = DateTime.MinValue;
        private DateTime _lastImpulse = DateTime.MinValue;
        private DateTime _lastRestoreAttempt = DateTime.MinValue;
        private bool _warnedMinimized;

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
                        byte fscan = (byte)Native.MapVirtualKey(FireKeyVk, 0);
                        Native.keybd_event((byte)FireKeyVk, fscan, 0, IntPtr.Zero);
                        Sleep(HoldMs);
                        Native.keybd_event((byte)FireKeyVk, fscan, Native.KEYEVENTF_KEYUP, IntPtr.Zero);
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
                byte scan = (byte)Native.MapVirtualKey(Native.VK_SPACE, 0);
                Native.keybd_event((byte)Native.VK_SPACE, scan, 0, IntPtr.Zero);
                Sleep(HoldMs);
                Native.keybd_event((byte)Native.VK_SPACE, scan, Native.KEYEVENTF_KEYUP, IntPtr.Zero);
                _lastJump = now;
                Emit("Прыжок (Space)");
            }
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
            Sleep(Math.Max(10, holdMs));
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
        private readonly ToggleSwitch _tglLmb;
        private readonly ToggleSwitch _tglJump;
        private readonly ToggleSwitch _tglKeepAlive;
        private readonly DarkSelect _cmbLmbMode;
        private readonly DarkSelect _cmbFireKey;
        private readonly DarkNumeric _numImpulse;
        private readonly DarkNumeric _numJump;
        private readonly DarkNumeric _numHold;
        private readonly DarkSelect _cmbBackend;
        private readonly ModernButton _btnStart;
        private readonly ModernButton _btnStop;
        private readonly TextBox _log;
        private readonly Label _lblStatus;
        private readonly PulseDot _dot;
        private readonly System.Windows.Forms.Timer _statusTimer;
        private DateTime _startedAt;
        private bool _reallyClosing;

        public MainForm()
        {
            Text = "AntiAFK Pro";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(600, 748);
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            Font = new Font("Segoe UI", 9f);
            DoubleBuffered = true;
            Icon = LoadAppIcon();

            // --- top pill nav ---
            CardPanel nav = new CardPanel();
            nav.Location = new Point(24, 20);
            nav.Size = new Size(552, 58);
            nav.Radius = 29;
            nav.FillColor = Theme.Card;
            nav.BorderColor = Theme.CardBorder;
            Controls.Add(nav);

            PictureBox logo = new PictureBox();
            logo.Location = new Point(15, 13);
            logo.Size = new Size(32, 32);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.BackColor = Theme.Card;
            logo.Image = LoadAppIcon().ToBitmap();
            nav.Controls.Add(logo);

            Label title = new Label();
            title.Text = "AntiAFK Pro";
            title.Font = new Font("Segoe UI Semibold", 11.5f, FontStyle.Bold);
            title.ForeColor = Theme.Text;
            title.BackColor = Theme.Card;
            title.Location = new Point(58, 17);
            title.AutoSize = true;
            nav.Controls.Add(title);

            _dot = new PulseDot();
            _dot.Location = new Point(382, 23);
            _dot.BackColor = Theme.Card;
            nav.Controls.Add(_dot);

            _lblStatus = new Label();
            _lblStatus.Text = "Fortnite не запущен";
            _lblStatus.Font = new Font("Segoe UI", 8.5f);
            _lblStatus.ForeColor = Theme.Muted;
            _lblStatus.BackColor = Theme.Card;
            _lblStatus.Location = new Point(400, 17);
            _lblStatus.Size = new Size(140, 24);
            _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            nav.Controls.Add(_lblStatus);

            Label tagline = new Label();
            tagline.Text = "Fortnite · авто-огонь и прыжок";
            tagline.Font = new Font("Segoe UI", 8.5f);
            tagline.ForeColor = Theme.Muted;
            tagline.BackColor = Theme.Background;
            tagline.Location = new Point(26, 88);
            tagline.AutoSize = true;
            Controls.Add(tagline);

            // --- card: control ---
            CardPanel card1 = new CardPanel();
            card1.Location = new Point(24, 110);
            card1.Size = new Size(552, 156);
            Controls.Add(card1);

            card1.Controls.Add(MakeCardTitle("Управление", 24, 18));

            card1.Controls.Add(MakeLabel("Авто-огонь", 24, 48, Theme.Text, 10f));
            card1.Controls.Add(MakeLabel("Стрельба по таймеру", 24, 70, Theme.Muted, 8f));

            _tglLmb = new ToggleSwitch();
            _tglLmb.Location = new Point(474, 50);
            _tglLmb.Checked = true;
            _tglLmb.CheckedChanged += delegate { UpdateEnabledState(); };
            card1.Controls.Add(_tglLmb);

            card1.Controls.Add(MakeDivider(24, 96, 504));

            card1.Controls.Add(MakeLabel("Прыжок", 24, 108, Theme.Text, 10f));
            card1.Controls.Add(MakeLabel("Пробел по таймеру", 24, 130, Theme.Muted, 8f));

            _tglJump = new ToggleSwitch();
            _tglJump.Location = new Point(474, 110);
            _tglJump.Checked = true;
            _tglJump.CheckedChanged += delegate { UpdateEnabledState(); };
            card1.Controls.Add(_tglJump);

            // --- card: settings ---
            CardPanel card2 = new CardPanel();
            card2.Location = new Point(24, 276);
            card2.Size = new Size(552, 232);
            Controls.Add(card2);

            card2.Controls.Add(MakeCardTitle("Параметры", 24, 18));

            card2.Controls.Add(MakeLabel("Режим огня", 24, 54, Theme.Muted, 8.5f));
            _cmbLmbMode = new DarkSelect();
            _cmbLmbMode.Items.Add("Удержание ЛКМ");
            _cmbLmbMode.Items.Add("Импульсы ЛКМ");
            _cmbLmbMode.Items.Add("Клавиша клавиатуры");
            _cmbLmbMode.SelectedIndex = 0;
            _cmbLmbMode.Location = new Point(204, 50);
            _cmbLmbMode.Size = new Size(324, 26);
            _cmbLmbMode.SelectedIndexChanged += delegate { UpdateEnabledState(); };
            card2.Controls.Add(_cmbLmbMode);

            _cmbFireKey = new DarkSelect();
            string[] fireKeys = new string[] { "K", "J", "L", "U", "I", "O", "P", "N", "M", "H" };
            for (int i = 0; i < fireKeys.Length; i++) _cmbFireKey.Items.Add(fireKeys[i]);
            _cmbFireKey.SelectedIndex = 0;
            _cmbFireKey.Location = new Point(432, 50);
            _cmbFireKey.Size = new Size(96, 26);
            _cmbFireKey.Visible = false;
            _cmbFireKey.SelectedIndexChanged += delegate { UpdateEnabledState(); };
            card2.Controls.Add(_cmbFireKey);

            card2.Controls.Add(MakeLabel("Интервал, мс", 24, 92, Theme.Muted, 8.5f));
            _numImpulse = MakeNumeric(204, 88, 110, 20, 5000, 100, 10);
            card2.Controls.Add(_numImpulse);

            card2.Controls.Add(MakeLabel("Прыжок каждые", 24, 130, Theme.Muted, 8.5f));
            _numJump = MakeNumeric(150, 126, 64, 1, 3600, 10, 1);
            card2.Controls.Add(_numJump);
            card2.Controls.Add(MakeLabel("сек", 222, 130, Theme.Muted, 8.5f));
            card2.Controls.Add(MakeLabel("Удержание, мс", 300, 130, Theme.Muted, 8.5f));
            _numHold = MakeNumeric(432, 126, 96, 10, 2000, 50, 10);
            card2.Controls.Add(_numHold);

            card2.Controls.Add(MakeLabel("Способ ввода", 24, 168, Theme.Muted, 8.5f));
            _cmbBackend = new DarkSelect();
            _cmbBackend.Items.Add("PostMessage — игра за другими окнами");
            _cmbBackend.Items.Add("SendInput — игра в фокусе");
            _cmbBackend.SelectedIndex = 0;
            _cmbBackend.Location = new Point(204, 164);
            _cmbBackend.Size = new Size(324, 26);
            card2.Controls.Add(_cmbBackend);

            card2.Controls.Add(MakeLabel("Не давать игре сворачиваться", 24, 200, Theme.Muted, 8.5f));
            _tglKeepAlive = new ToggleSwitch();
            _tglKeepAlive.Location = new Point(474, 196);
            _tglKeepAlive.Checked = true;
            _tglKeepAlive.CheckedChanged += delegate { UpdateEnabledState(); };
            card2.Controls.Add(_tglKeepAlive);

            // --- buttons ---
            _btnStart = new ModernButton();
            _btnStart.Text = "СТАРТ · F8";
            _btnStart.Style = ModernButton.ButtonStyle.Primary;
            _btnStart.Location = new Point(24, 522);
            _btnStart.Size = new Size(340, 52);
            _btnStart.BackColor = Theme.Background;
            _btnStart.Click += delegate { StartEngine(); };
            Controls.Add(_btnStart);

            _btnStop = new ModernButton();
            _btnStop.Text = "СТОП · F9";
            _btnStop.Style = ModernButton.ButtonStyle.Secondary;
            _btnStop.Location = new Point(376, 522);
            _btnStop.Size = new Size(200, 52);
            _btnStop.BackColor = Theme.Background;
            _btnStop.Click += delegate { StopEngine(); };
            Controls.Add(_btnStop);

            Label hint = MakeLabel("F8 — старт/стоп · F9 — стоп · сворачивание окна программы — в трей",
                26, 588, Theme.Muted, 8f);
            hint.BackColor = Theme.Background;
            Controls.Add(hint);

            // --- log ---
            CardPanel logCard = new CardPanel();
            logCard.Location = new Point(24, 614);
            logCard.Size = new Size(552, 110);
            logCard.FillColor = Theme.LogBack;
            logCard.BorderColor = Theme.CardBorder;
            Controls.Add(logCard);

            _log = new TextBox();
            _log.Multiline = true;
            _log.ReadOnly = true;
            _log.BorderStyle = BorderStyle.None;
            _log.ScrollBars = ScrollBars.None;
            _log.BackColor = Theme.LogBack;
            _log.ForeColor = Color.FromArgb(185, 185, 185);
            _log.Font = new Font("Consolas", 8.25f);
            _log.Location = new Point(16, 14);
            _log.Size = new Size(520, 82);
            logCard.Controls.Add(_log);

            _engine.Log += delegate(string message) { AppendLog(message); };
            _engine.RunningChanged += delegate(bool running)
            {
                if (IsHandleCreated && !IsDisposed)
                {
                    try { BeginInvoke((Action)delegate { UpdateEnabledState(); }); }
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

            LoadSettings();
            UpdateEnabledState();
            RefreshStatus();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            AppendLog("Готово. Цель: Fortnite. Нажмите СТАРТ (F8).");
            AppendLog("Совет: авто-огонь в фоне — режим «Клавиша клавиатуры»; назначьте K второй клавишей огня в Fortnite.");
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

        private static Label MakeLabel(string text, int x, int y, Color color, float size)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.ForeColor = color;
            label.BackColor = Theme.Card;
            label.Font = new Font("Segoe UI", size);
            return label;
        }

        private static Label MakeCardTitle(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            label.ForeColor = Theme.Text;
            label.BackColor = Theme.Card;
            label.Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold);
            return label;
        }

        private static Label MakeDivider(int x, int y, int width)
        {
            Label line = new Label();
            line.Location = new Point(x, y);
            line.Size = new Size(width, 1);
            line.BackColor = Color.FromArgb(28, 28, 28);
            return line;
        }

        private static DarkNumeric MakeNumeric(int x, int y, int width, int min, int max, int value, int increment)
        {
            DarkNumeric box = new DarkNumeric();
            box.Minimum = min;
            box.Maximum = max;
            box.Value = value;
            box.Increment = increment;
            box.Location = new Point(x, y);
            box.Size = new Size(width, 26);
            return box;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.RegisterHotKey(Handle, HotkeyToggle, Native.MOD_NOREPEAT, (int)Keys.F8);
            Native.RegisterHotKey(Handle, HotkeyStop, Native.MOD_NOREPEAT, (int)Keys.F9);
            int enabled = 1;
            if (Native.DwmSetWindowAttribute(Handle, 20, ref enabled, sizeof(int)) != 0)
            {
                Native.DwmSetWindowAttribute(Handle, 19, ref enabled, sizeof(int));
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            Native.UnregisterHotKey(Handle, HotkeyToggle);
            Native.UnregisterHotKey(Handle, HotkeyStop);
            base.OnHandleDestroyed(e);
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
                _lblStatus.Text = string.Format("Работает · {0:00}:{1:00}", (int)elapsed.TotalMinutes, elapsed.Seconds);
                _lblStatus.ForeColor = Theme.Text;
                _dot.Active = true;
                _dot.DotColor = Theme.White;
                return;
            }

            FoundWindow w = GameWindow.Find();
            if (w != null)
            {
                if (w.Minimized)
                {
                    _lblStatus.Text = _tglKeepAlive.Checked
                        ? "Fortnite свёрнут — разворачиваю"
                        : "Fortnite свёрнут — ввод не работает";
                    _lblStatus.ForeColor = Theme.Muted;
                    _dot.Active = false;
                    _dot.DotColor = Theme.Dim;
                    return;
                }
                _lblStatus.Text = "Fortnite готов";
                _lblStatus.ForeColor = Theme.Text;
                _dot.Active = false;
                _dot.DotColor = Color.FromArgb(190, 190, 190);
            }
            else
            {
                _lblStatus.Text = "Fortnite не запущен";
                _lblStatus.ForeColor = Theme.Muted;
                _dot.Active = false;
                _dot.DotColor = Theme.Dim;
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
            _numJump.Enabled = !running && _tglJump.Checked;
            _numHold.Enabled = !running;
            _cmbLmbMode.Enabled = !running && _tglLmb.Checked;
            bool keyMode = _cmbLmbMode.SelectedIndex == 2;
            _cmbLmbMode.Width = keyMode ? 220 : 324;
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
            string line = DateTime.Now.ToString("HH:mm:ss") + "  " + message;
            _log.AppendText(line + Environment.NewLine);
            if (_log.TextLength > 60000)
            {
                _log.Text = _log.Text.Substring(_log.TextLength - 30000);
            }
            _log.SelectionStart = _log.TextLength;
            _log.ScrollToCaret();
        }

        private void RestoreFromTray()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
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
