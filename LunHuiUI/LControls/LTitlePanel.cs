using LunHuiUI.LHelps;
using LunHuiUI.LControlsBase;
using LunHuiUI.LThemes;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;

namespace LunHuiUI.LControls
{
    public partial class LTitlePanel : LContainerControl
    {
        public LTitlePanel()
        {
            //InitializeComponent();
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            this.Padding = new Padding(borderWidth + 4, titleHeight + borderWidth + 4, borderWidth + 4, borderWidth + 4);
            this.AutoScroll = false;
            //btRect = new Rectangle(this.Width - titleHeight - 2, 0 - borderWidth + 3, titleHeight, titleHeight);

            int rightMargin = borderWidth + 4;
            btRect = new Rectangle(this.Width - titleHeight - rightMargin, rightMargin, titleHeight, titleHeight);




            if (!UseCustomTheme)
            {
                borderColor = ThemeManager.PrimaryColor;
                BackColor = ThemeManager.BackColor;
                ForeColor = ThemeManager.ForeColor;
                titleForeColor = ThemeManager.TitleForeColor;
            }
            oldHeight = this.Height;
        }

        

        public override void OnThemeChanged()
        {
            base.OnThemeChanged();
            if (!UseCustomTheme)
            {
                borderColor = ThemeManager.PrimaryColor;
                BackColor = ThemeManager.BackColor;
                ForeColor = ThemeManager.ForeColor;
                titleForeColor = ThemeManager.TitleForeColor;
                Invalidate();
            }
        }

        #region 私有字段
        private Rectangle btRect;
        private Color borderColor = ThemeManager.PrimaryColor;//边框颜色
        private bool showBorder = true;//是否显示边框
        private int borderWidth = 1;//边框宽度
        private int _cornerRadius = 4;//圆角大小
        private int titleHeight = 30;//标题高度
        private bool leftTitle = true; //控件标题位置（true为居左，false居中）
        private Color titleForeColor = Color.White;//标题栏字体以及控制按钮颜色
        #endregion

        #region 属性

        /// <summary>
        /// 标题栏文字按钮颜色
        /// </summary>
        [Category("LForm外观")]
        [Description("窗体标题栏文字及控制按钮颜色"), DefaultValue(typeof(Color), "255,255,255"), Browsable(true)]
        public Color TitleForeColor
        {
            get { return titleForeColor; }
            set
            {
                titleForeColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 标题位置
        /// </summary>
        [Category("LTitlePanel外观")]
        [Description("控件标题位置（true为居左，false居中）")]
        [DefaultValue(true), Browsable(true)]
        public bool LeftTitle
        {
            get
            {
                return leftTitle;
            }
            set
            {
                leftTitle = value;
                Invalidate();
            }
        }

        [Category("LTitlePanel外观")]
        [Description("标题栏高度")]
        [DefaultValue(30), Browsable(true)]
        public int TitleHeight
        {
            get { return titleHeight; }
            set
            {
                titleHeight = value;
                this.Padding = new Padding(borderWidth + 4, titleHeight + borderWidth + 4, borderWidth + 4, borderWidth + 4);
                //btRect = new Rectangle(this.Width - titleHeight - 2, 0-borderWidth + 3, titleHeight, titleHeight);

                int rightMargin = borderWidth + 4;
                btRect = new Rectangle(this.Width - titleHeight - rightMargin, rightMargin, titleHeight, titleHeight);

                Invalidate();
            }
        }
        [Category("LTitlePanel外观")]
        [Description("边框宽度")]
        [DefaultValue(1), Browsable(true)]
        public int BorderWidth
        {
            get { return borderWidth; }
            set
            {
                borderWidth = Math.Max(0, value);
                this.Padding = new Padding(borderWidth + 4, titleHeight + borderWidth + 4, borderWidth + 4, borderWidth + 4);
                //btRect = new Rectangle(this.Width - titleHeight - 2, 0-borderWidth + 3, titleHeight, titleHeight);

                int rightMargin = borderWidth + 4;
                btRect = new Rectangle(this.Width - titleHeight - rightMargin, rightMargin, titleHeight, titleHeight);

                Invalidate();
            }
        }

        [Category("LTitlePanel外观")]
        [Description("是否显示边框")]
        [DefaultValue(true), Browsable(true)]
        public bool ShowBorder
        {
            get { return showBorder; }
            set
            {
                showBorder = value;
                Invalidate();
            }
        }

        [Category("LTitlePanel外观")]
        [Description("圆角半径")]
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

        [Category("LTitlePanel外观")]
        [Description("边框颜色，UseCustomTheme=true才生效")]
        [DefaultValue(typeof(Color), "30, 136, 229"), Browsable(true)]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                Invalidate();
            }
        }
        #endregion

        #region 重写或隐藏的属性与方法
        public override DockStyle Dock
        {
            get { return base.Dock; }
            set
            {
                // 只放行 None / Top / Bottom
                if (value == DockStyle.Left || value == DockStyle.Right || value == DockStyle.Fill) return;

                if (base.Dock != value) base.Dock = value;
            } 
        }

        public new Color BackColor
        {
            get
            {
                return base.BackColor;
            }
            set
            {
                if (value == Color.Transparent)
                {
                    MessageBox.Show("LTitlePanel背景不能为透明色", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                base.BackColor = value;
                Invalidate();
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool AutoScroll
        {
            get { return base.AutoScroll; }
            set
            {
                base.AutoScroll = false;
            }
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            //btRect = new Rectangle(this.Width - titleHeight - 2, 0 - borderWidth + 3, titleHeight, titleHeight);

            int rightMargin = borderWidth + 4;
            btRect = new Rectangle(this.Width - titleHeight - rightMargin / 2, rightMargin / 2, titleHeight, titleHeight);


        }

        private bool isInBtRect = false;
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (btRect.Contains(e.Location))
            {
                isInBtRect = true;
            }
            else
            {
                isInBtRect = false;
            }
            Invalidate();

        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isInBtRect = false;
            Invalidate();
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (Enabled && btRect.Contains(e.Location))
            {
                if (e.Button == MouseButtons.Left) OnButtonClick(e);
            }
            base.OnMouseDown(e);
        }
        #endregion

        private List<Control> listControls = new List<Control>();
        protected virtual void OnButtonClick(MouseEventArgs e)
        {
            if (isOpen)
            {
                foreach (Control item in this.Controls)
                {
                    if (item.Visible == true)
                    {
                        listControls.Add(item);
                        item.Visible = false;
                    }
                }
                // 当前展开 → 执行收起
                oldHeight = this.Height;    // 记录原来完整高度
                this.Height = titleHeight + 4;  // 只保留标题栏高度
                isOpen = false;
            }
            else
            {
                // 当前收起 → 恢复展开
                if (oldHeight > 0)
                {
                    this.Height = oldHeight;
                }
                foreach (var item in listControls)
                {
                    if (item.Visible == false)
                    {
                        item.Visible = true;
                    }
                }
                listControls.Clear();
                isOpen = true;
            }
            Invalidate(); // 重绘，刷新箭头图标
        }
        private bool isOpen = true;
        private int oldHeight = 0;

        /// <summary>
        /// 计算需要的内部边距：必须大于等于边框预留和圆角半径，防止子控件压边框
        /// </summary>
        private Padding GetDesiredPadding()
        {
            int val = Math.Max(borderWidth + 4, _cornerRadius);
            return new Padding(val, titleHeight + val, val, val);
        }

        /// <summary>
        /// 将base.Padding强制同步为我们计算出来的值
        /// </summary>
        private void SyncInnerPadding()
        {
            var wantPad = GetDesiredPadding();
            if (base.Padding.Equals(wantPad))
                return;

            base.Padding = wantPad;
        }

        /// <summary>
        /// 系统/设计器修改base.Padding触发，立刻复原
        /// </summary>
        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            var wantPad = GetDesiredPadding();
            if (!base.Padding.Equals(wantPad))
            {
                SyncInnerPadding();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            var baseState = g.Save();
            #region 绘制边框及标题栏背景
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TranslateTransform(0.5f, 0.5f);

            Color bgColor = UseCustomTheme ? BackColor : ThemeManager.BackColor;
            g.Clear(bgColor);
            Color drawColor = UseCustomTheme ? borderColor : ThemeManager.PrimaryColor;
            if (!Enabled) drawColor = Color.FromArgb(200, 200, 200);

            int pad = borderWidth + 4;
            int lineOffset = pad / 2;

            int rightOffset = VScroll ? SystemInformation.VerticalScrollBarWidth : 0;
            int bottomOffset = HScroll ? SystemInformation.HorizontalScrollBarHeight : 0;

            Rectangle rect = new Rectangle(
                lineOffset,
                lineOffset,
                Width - pad - rightOffset,
                Height - pad - bottomOffset
            );
            Rectangle titleRect = new Rectangle
            (
                lineOffset,
                lineOffset,
                Width - pad - rightOffset,
                isOpen ? titleHeight : rect.Height
            );

            // 只有展开的时候才画外层整体边框
            if (showBorder && borderWidth > 0 && isOpen)
            {
                if (rect.Width > 0 && rect.Height > 0)
                {
                    using (var path = RectangleHelp.CreateRoundedRectanglePath(rect, _cornerRadius))
                    using (Pen pen = new Pen(drawColor, borderWidth))
                    {
                        pen.Alignment = PenAlignment.Center;
                        g.DrawPath(pen, path);
                    }
                }
            }

            if (titleHeight > 0 && this.Height >= titleHeight)
            {
                if (titleRect.Width > 0 && titleRect.Height > 0)
                {
                    using (var path = isOpen ? RectangleHelp.CreateTopRoundedRectanglePath(titleRect, _cornerRadius) : RectangleHelp.CreateRoundedRectanglePath(titleRect, _cornerRadius))
                    using (Brush b = new SolidBrush(drawColor))
                    {
                        g.FillPath(b, path);

                        if (isOpen)
                        {
                            // 展开：标题栏底边硬边修发虚
                            using (Pen edgePen = new Pen(drawColor, 1))
                            {
                                var oldSmooth = g.SmoothingMode;
                                var oldPixel = g.PixelOffsetMode;
                                g.SmoothingMode = SmoothingMode.None;
                                g.PixelOffsetMode = PixelOffsetMode.HighSpeed;

                                g.DrawPath(edgePen, path);

                                g.SmoothingMode = oldSmooth;
                                g.PixelOffsetMode = oldPixel;
                            }
                        }
                        else
                        {
                            // 收起：用粗笔直接描这个标题路径，和填充完全同源
                            if (showBorder && borderWidth > 0)
                            {
                                using (Pen pen = new Pen(drawColor, borderWidth))
                                {
                                    pen.Alignment = PenAlignment.Center;
                                    g.DrawPath(pen, path);
                                }
                            }
                        }
                    }
                }
            }
            #endregion
            #region 绘制标题栏文字
            Color titleforecolor = UseCustomTheme ? titleForeColor : ThemeManager.TitleForeColor;
            if (!Enabled) titleforecolor = Color.FromArgb(160, 160, 160);
            Size sf = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            int titleY = (titleHeight - sf.Height) / 2 + titleRect.Top;
            int leftX = titleRect.Left + titleY;
            int xx = (Width - sf.Width) / 2;

            if (titleRect.Width - 5 >= sf.Width)
            {
                using (Pen p = new Pen(titleforecolor))
                {
                    if (leftTitle)
                    {
                        TextRenderer.DrawText(
                            g,
                            Text,
                            Font,
                            new Point(leftX, titleY),
                            p.Color,
                            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                        );
                    }
                    else
                    {
                        int maxSafeX = Width - sf.Width - 5;
                        if (xx > maxSafeX)
                        {
                            xx = maxSafeX;
                        }
                        TextRenderer.DrawText(
                            g,
                            Text,
                            Font,
                            new Point(xx, titleY),
                            p.Color,
                            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                        );
                    }
                }
            }
            #endregion
            #region 绘制右侧按钮
            Color fill = (drawColor.R * 0.299 + drawColor.G * 0.578 + drawColor.B * 0.114 >= 128)
                ? Color.FromArgb(30, Color.FromArgb(60, 60, 60))
                : Color.FromArgb(75, Color.White);

            using (Brush hoverBrush = new SolidBrush(fill))
            using (Pen btnPen = new Pen(titleforecolor, 1))
            {
                if (isInBtRect)
                {
                    var btnState = g.Save();
                    g.ResetTransform();
                    using (GraphicsPath path = RectangleHelp.CreateRoundedRectanglePath(btRect, this.CornerRadius))
                    {
                        g.FillPath(hoverBrush, path);
                    }
                    g.Restore(btnState);
                }

                int L = 9;
                PointF btnCenter = new PointF(btRect.X + btRect.Width / 2f, btRect.Y + btRect.Height / 2f);
                float triHeight = (float)(L * 0.7071);
                float boxTopY = btnCenter.Y - triHeight / 2f;

                if (isOpen)
                {
                    // ∧ 尖角朝上（点击收起）
                    PointF p2 = new PointF(btnCenter.X - triHeight, boxTopY + triHeight);
                    PointF p3 = new PointF(btnCenter.X + triHeight, boxTopY + triHeight);
                    PointF p1 = new PointF(btnCenter.X, boxTopY);

                    g.DrawLine(btnPen, p1, p2);
                    g.DrawLine(btnPen, p1, p3);
                }
                else
                {
                    // ∨ 尖角朝下（点击展开）
                    PointF p2 = new PointF(btnCenter.X - triHeight, boxTopY);
                    PointF p3 = new PointF(btnCenter.X + triHeight, boxTopY);
                    PointF p1 = new PointF(btnCenter.X, boxTopY + triHeight);

                    g.DrawLine(btnPen, p1, p2);
                    g.DrawLine(btnPen, p1, p3);
                }
            }
            #endregion

            g.Restore(baseState);
        }


    }
}