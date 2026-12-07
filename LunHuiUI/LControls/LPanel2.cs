using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using LunHuiUI.LHelps;
using LunHuiUI.LControlsBase;
using LunHuiUI.LThemes;

namespace LunHuiUI.LControls
{
    public partial class LPanel2 : LContainerControl
    {
        private readonly Panel _contentPanel;
        private readonly Timer _scrollStopTimer;

        private Color borderColor = ThemeManager.PrimaryColor;
        private bool showBorder = true;
        private int borderWidth = 1;
        private int _cornerRadius = 4;

        public LPanel2()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                AllowDrop = true,
                Visible = false // 默认不可见
            };
            // 【核心修复 1】：在构造函数里不把它加到 Controls 集合里！等运行时再加！

            _scrollStopTimer = new Timer
            {
                Interval = 25
            };
            _scrollStopTimer.Tick += (s, e) =>
            {
                _scrollStopTimer.Stop();
                Invalidate(true);
            };

            this.Padding = new Padding(borderWidth + 4);

            if (!UseCustomTheme)
            {
                borderColor = ThemeManager.PrimaryColor;
                BackColor = ThemeManager.BackColor;
            }
            SyncContentBackColor();
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            if (DesignMode) return; // 设计器直接跳过

            // 【核心修复 2】：运行时，把内部面板加进去，并设为可见
            if (!this.Controls.Contains(_contentPanel))
            {
                this.Controls.Add(_contentPanel);
            }
            _contentPanel.Visible = true;

            // 将外部（设计器里拖放的）控件迁移到内部滚动面板
            var list = new List<Control>(this.Controls.Cast<Control>());
            foreach (var c in list)
            {
                if (c != _contentPanel)
                {
                    this.Controls.Remove(c);
                    _contentPanel.Controls.Add(c);
                }
            }
        }

        private void SyncContentBackColor()
        {
            if (_contentPanel != null)
            {
                _contentPanel.BackColor = UseCustomTheme ? this.BackColor : ThemeManager.BackColor;
            }
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            SyncContentBackColor();
        }

        public override void OnThemeChanged()
        {
            base.OnThemeChanged();
            if (!UseCustomTheme)
            {
                borderColor = ThemeManager.PrimaryColor;
                BackColor = ThemeManager.BackColor;
                Invalidate();
            }
        }
        /*
         
         
        [Category("LPanel外观")]
        [Description("边框宽度")]
        [DefaultValue(1), Browsable(true)]

         */
        [Category("LPanel2外观")]
        [Description("边框宽度")]
        [DefaultValue(1), Browsable(true)]
        public int BorderWidth
        {
            get { return borderWidth; }
            set
            {
                borderWidth = Math.Max(0, value);
                this.Padding = new Padding(borderWidth + 4);
                Invalidate();
            }
        }

        [Category("LPanel2外观")]
        [Description("是否显示边框")]
        [DefaultValue(true), Browsable(true)]
        public virtual bool ShowBorder
        {
            get { return showBorder; }
            set
            {
                showBorder = value;
                Invalidate();
            }
        }

        [Category("LPanel2外观")]
        [Description("圆角大小")]
        [DefaultValue(4), Browsable(true)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set
            {
                _cornerRadius = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("LPanel外观")]
        [Description("边框颜色")]
        [DefaultValue(typeof(Color),"30,136,229"), Browsable(true)]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                Invalidate();
            }
        }

        /// <summary>内容滚动区，设计器拖放、序列化目标，运行时添加控件都在这里</summary>
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Category("LPanel内部")]
        public Panel ContentPanel => _contentPanel;

        public new Color BackColor
        {
            get => base.BackColor;
            set
            {
                if (value == Color.Transparent)
                {
                    MessageBox.Show("LPanel背景不能为透明色", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                base.BackColor = value;
            }
        }

        private Padding GetDesiredPadding()
        {
            int val = Math.Max(borderWidth + 4, _cornerRadius);
            return new Padding(val);
        }

        private void SyncInnerPadding()
        {
            var wantPad = GetDesiredPadding();
            if (!base.Padding.Equals(wantPad))
                base.Padding = wantPad;
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            SyncInnerPadding();
        }

        protected override void OnScroll(ScrollEventArgs se)
        {
            base.OnScroll(se);
            _scrollStopTimer.Stop();
            _scrollStopTimer.Start();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            _scrollStopTimer.Stop();
            _scrollStopTimer.Start();
        }

        private const int WM_MOUSEWHEEL = 0x020A;
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_MOUSEWHEEL)
            {
                _scrollStopTimer.Stop();
                _scrollStopTimer.Start();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int pad = Padding.All;
            int lineOffset = pad / 2;

            Rectangle rect = new Rectangle(
                lineOffset,
                lineOffset,
                Width - pad,
                Height - pad
            );
            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            using (var backPath = RectangleHelp.CreateRoundedRectanglePath(rect, _cornerRadius))
            using (SolidBrush backBrush = new SolidBrush(BackColor))
            {
                g.FillPath(backBrush, backPath);
            }

            using (var roundedPath = RectangleHelp.CreateRoundedRectanglePath(rect, _cornerRadius))
            using (var outerRegion = new Region(this.ClientRectangle))
            {
                outerRegion.Exclude(roundedPath);
                using (SolidBrush brush = new SolidBrush(BackColor))
                {
                    g.FillRegion(brush, outerRegion);
                }
            }

            if (showBorder && borderWidth > 0)
            {
                Color drawColor = UseCustomTheme ? borderColor : ThemeManager.PrimaryColor;
                if (!Enabled) drawColor = Color.FromArgb(200, drawColor);

                using (var path = RectangleHelp.CreateRoundedRectanglePath(rect, _cornerRadius))
                using (Pen pen = new Pen(drawColor, borderWidth))
                {
                    pen.Alignment = PenAlignment.Center;
                    g.DrawPath(pen, path);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _scrollStopTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}