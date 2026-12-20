using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LEventArgs;
using LunHuiUI.LHelps;
using LunHuiUI.LInterfaces;
using LunHuiUI.LThemes;

namespace LunHuiUI.LControls
{
    public class LListBox : ListBox, LThemeInterface
    {
        private int _hoverIndex = -1;
        private int _cornerRadius = 4;
        private int _borderWidth = 1;

        private Color _borderColor = LThemeManager.PrimaryColor;
        private Color _selectedColor = LThemeManager.PrimaryColor;
        private Color _hoverColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.5f);
        private Color _separatorColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.8f); // 分割线颜色

        private bool _useCustomTheme = false;
        [Category("LunhuiUI")]
        [Description("是否使用自定义主题"), DefaultValue(false)]
        public bool UseCustomTheme
        {
            get => _useCustomTheme;
            set
            {
                if (_useCustomTheme == value) return;
                _useCustomTheme = value;
                OnThemeChanged();
            }
        }

        public LListBox()
        {
            BorderStyle = BorderStyle.None;
            DrawMode = DrawMode.OwnerDrawFixed;
            ItemHeight = 30;
            IntegralHeight = false;
            DoubleBuffered = true;

            if (!UseCustomTheme)
            {
                BackColor = LThemeManager.BackColor;
                ForeColor = LThemeManager.ForeColor;
                _selectedColor = LThemeManager.PrimaryColor;
                _hoverColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.5f);
                _borderColor = LThemeManager.PrimaryColor;
                _separatorColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.8f);
            }

            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);

            MouseMove += LListBox_MouseMove;
            MouseLeave += LListBox_MouseLeave;
            DrawItem += LListBox_DrawItem;

            LThemeManager.Register(this);
        }

        #region 属性
        [Category("LListBox外观"), DefaultValue(4)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); }
        }

        [Category("LListBox外观"), DefaultValue(1)]
        public int BorderWidth
        {
            get => _borderWidth;
            set { _borderWidth = Math.Max(0, value); Invalidate(); }
        }

        [Category("LListBox外观")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("LListBox外观")]
        public Color SelectedColor
        {
            get => _selectedColor;
            set { _selectedColor = value; Invalidate(); }
        }

        [Category("LListBox外观")]
        public Color HoverColor
        {
            get => _hoverColor;
            set { _hoverColor = value; Invalidate(); }
        }

        [Category("LListBox外观")]
        public Color SeparatorColor
        {
            get => _separatorColor;
            set { _separatorColor = value; Invalidate(); }
        }

        [Category("LListBox外观")]
        [Description("是否显示每项底部的分割线"), DefaultValue(true)]
        public bool ShowSeparator { get; set; } = true;
        #endregion

        #region 核心绘图与圆角裁剪
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateRegion();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (GraphicsPath path = RectangleHelp.CreateRoundedRectanglePath(new Rectangle(0, 0, Width, Height), _cornerRadius))
            {
                this.Region = new Region(path);
            }
        }

        private const int WM_PAINT = 0x000F;
        private const int WM_ERASEBKGND = 0x0014;
        private const int WM_VSCROLL = 0x0115;

        protected override void WndProc(ref Message m)
        {
            // 1. 如果在绘图或擦除背景，让系统先画完（系统会画原生列表项）
            if (m.Msg == WM_PAINT || m.Msg == WM_ERASEBKGND)
            {
                base.WndProc(ref m);
                DrawOuterBorder();
                return;
            }

            // 2. 【终极防闪烁】：拦截滚轮滚动，强制使用 Invalidate 重绘，杜绝底层平移像素
            if (m.Msg == WM_VSCROLL)
            {
                base.WndProc(ref m);
                this.Invalidate();
                return;
            }

            base.WndProc(ref m);
        }

        private void DrawOuterBorder()
        {
            if (!IsHandleCreated) return;

            using (Graphics g = Graphics.FromHwnd(this.Handle))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // 【核心修复】：向内收缩半个像素/一个像素，避开原生滚动条压住边缘
                // 如果 BorderWidth 是 1，就用 (0,0, Width-2, Height-2) 避开右侧滚动条边缘
                int offset = Math.Max(1, _borderWidth);
                Rectangle rect = new Rectangle(offset / 2, offset / 2, Width - offset - 1, Height - offset - 1);

                using (GraphicsPath path = RectangleHelp.CreateRoundedRectanglePath(rect, _cornerRadius))
                using (Pen pen = new Pen(_borderColor, _borderWidth))
                {
                    pen.Alignment = PenAlignment.Center;
                    g.DrawPath(pen, path);
                }
            }
        }
        #endregion

        #region 自绘项与悬浮
        private void LListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count) return;

            Graphics g = e.Graphics;
            Rectangle bounds = e.Bounds;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            bool isHover = e.Index == _hoverIndex;

            Color actualSelectedColor = UseCustomTheme ? _selectedColor : LThemeManager.PrimaryColor;
            Color actualHoverColor = UseCustomTheme ? _hoverColor : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.5f);

            Color bgColor;
            Color textColor;

            if (isSelected)
            {
                bgColor = actualSelectedColor;
                textColor = FormHelp.GetForeColor(bgColor);
            }
            else if (isHover)
            {
                bgColor = actualHoverColor;
                textColor = FormHelp.GetForeColor(bgColor);
            }
            else
            {
                bgColor = BackColor;
                textColor = ForeColor;
            }

            // 绘制背景
            using (SolidBrush bgBrush = new SolidBrush(bgColor))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            // 【新增】：绘制底部 1px 分割线
            if (ShowSeparator && e.Index < Items.Count - 1) // 最后一项不画
            {
                Color actualSeparator = UseCustomTheme ? _separatorColor : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.8f);
                using (Pen linePen = new Pen(actualSeparator, 1))
                {
                    // 分割线从左侧 10 像素开始，防止贴边太死
                    g.DrawLine(linePen, bounds.Left + 10, bounds.Bottom - 1, bounds.Right - 10, bounds.Bottom - 1);
                }
            }

            object itemObj = Items[e.Index];
            string itemText = GetItemText(itemObj);

            TextRenderer.DrawText(g, itemText, e.Font,
                new Rectangle(bounds.X + 10, bounds.Y, bounds.Width - 10, bounds.Height),
                textColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private void LListBox_MouseMove(object sender, MouseEventArgs e)
        {
            int hover = IndexFromPoint(e.Location);
            if (_hoverIndex != hover)
            {
                _hoverIndex = hover;
                Invalidate();
            }
        }

        private void LListBox_MouseLeave(object sender, EventArgs e)
        {
            if (_hoverIndex != -1)
            {
                _hoverIndex = -1;
                Invalidate();
            }
        }
        #endregion

        #region 主题联动
        public void OnThemeChanged()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OnThemeChanged));
                return;
            }

            if (!UseCustomTheme)
            {
                BackColor = LThemeManager.BackColor;
                ForeColor = LThemeManager.ForeColor;
                _selectedColor = LThemeManager.PrimaryColor;
                _hoverColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.5f);
                _borderColor = LThemeManager.PrimaryColor;
                _separatorColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.8f);
            }

            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) LThemeManager.Unregister(this);
            base.Dispose(disposing);
        }
        #endregion
    }
}