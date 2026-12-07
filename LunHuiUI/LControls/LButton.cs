using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LThemes;
using LunHuiUI.LHelps; // 确保引用了 ImageHelper 和 FormHelp
using LunHuiUI.LControlsBase;

namespace LunHuiUI.LControls
{

    [DesignerCategory("Code")]
    public class LButton : LControl
    {
        #region 自定义属性

        private int borderWidth = 1;//边框宽度
        [Category("LButton外观")]
        [Description("边框宽度")]
        [DefaultValue(1), Browsable(true)]
        public int BorderWidth
        {
            get { return borderWidth; }
            set
            {
                borderWidth = Math.Max(0, value);
                Invalidate();
            }
        }
        private Image image = null;

        [Category("LButton外观")]
        [Description("按钮图标")]
        [DefaultValue(typeof(Image)), Browsable(true)]
        public Image Image
        {
            get { return image; }
            set
            {
                image = value;
            }
        }

        private int _cornerRadius = 4;
        [Category("LButton外观")]
        [Description("按钮圆角半径"), DefaultValue(4)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        private Color _buttonColor = ThemeManager.PrimaryColor;
        [Category("LButton外观")]
        [Description("按钮背景色（默认跟随全局主题）")]
        public Color ButtonColor
        {
            get => _buttonColor;
            set {  _buttonColor = value; Invalidate(); }
        }

        private int _imageTextSpacing = 5;
        [Category("LButton外观")]
        [Description("图片与文字之间的间距"), DefaultValue(5)]
        public int ImageTextSpacing
        {
            get => _imageTextSpacing;
            set { _imageTextSpacing = value; Invalidate(); }
        }

        /// <summary>
        /// 是否使用Flat样式
        /// </summary>
        [Category("LButton外观")]
        [Description("是否使用Flat样式"), DefaultValue(false)]
        public bool UseFlatStyle
        {
            get {
                return _useFlatStyle;
            }
            set
            {
                _useFlatStyle = value;
                Invalidate();
            }
        }
        #endregion



        // 跟踪鼠标状态
        private bool _isHover = false;
        private bool _isPressed = false;

        private bool _useFlatStyle = false;//是否使用Flat样式
        public LButton()
        {
            // 开启双缓冲和自绘
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            base.ForeColor = Color.White;
            Font = new Font("微软雅黑", 10F);
            if (!UseCustomTheme)
            {
                _buttonColor = ThemeManager.PrimaryColor;
                BackColor = ThemeManager.BackColor;
            }

        }

        #region 隐藏的属性 


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new Image BackgroundImage { get { return base.BackgroundImage; } set { base.BackgroundImage = null; } }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new ImageLayout BackgroundImageLayout { get { return base.BackgroundImageLayout; } set { base.BackgroundImageLayout = ImageLayout.Zoom; } }



        #endregion

        #region 状态拦截
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);

            _isHover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHover = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _isPressed = false;
            Invalidate();
        }
        #endregion

        //protected override void OnPaint(PaintEventArgs pevent)
        //{
        //    Graphics g = pevent.Graphics;
        //    g.Clear(BackColor);
        //    // 【优化 1】开启最高质量的抗锯齿和合成模式
        //    g.SmoothingMode = SmoothingMode.AntiAlias;
        //    g.CompositingQuality = CompositingQuality.HighQuality;
        //    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        //    g.PixelOffsetMode = PixelOffsetMode.HighQuality; // 像素偏移，让边缘更锐利
        //    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        //    // 1. 计算当前状态的颜色
        //    Color bgColor = _buttonColor;
        //    Color textColor = _useCustomTheme ? ForeColor : FormHelp.GetForeColor(_buttonColor);
        //    Color flatBgColor = BackColor;
        //    if (!Enabled)
        //    {
        //        bgColor = flatBgColor = Color.FromArgb(200, 200, 200);
        //        textColor = Color.Gray;
        //    }
        //    else if (_isPressed)
        //    {
        //        bgColor = FormHelp.AdjustBrightness(_buttonColor, -0.15f);
        //        flatBgColor = FormHelp.AdjustBrightness(_buttonColor, 0.75f);


        //    }
        //    else if (_isHover)
        //    {
        //        bgColor = FormHelp.AdjustBrightness(_buttonColor, 0.15f);
        //        flatBgColor = FormHelp.AdjustBrightness(_buttonColor, 0.85f);
        //    }

        //    // 【优化 2】使用 RectangleF 并向内偏移 0.5 像素
        //    // GDI+ 画线时，如果坐标是整数（如 0,0），线会跨越两个像素，导致模糊和锯齿。
        //    // 偏移 0.5f 能让 1px 的线完美落在单个物理像素的中心。
        //    RectangleF rectF = new RectangleF(0.5f, 0.5f, Width - 1.0f, Height - 1.0f);

        //    // 【优化 3】如果你的 ImageHelper 只接受 Rectangle，可以强制转换（或者你把 ImageHelper 的参数改成 RectangleF）
        //    Rectangle rect = Rectangle.Round(rectF);

        //    // 为了让边框更平滑，我们单独处理圆角路径
        //    using (GraphicsPath path = ImageHelper.CreateRoundedRectanglePath(rect, _cornerRadius))
        //    {
        //        // 画背景
        //        using (SolidBrush bgBrush = new SolidBrush(bgColor))
        //        using(SolidBrush flatBgBrush = new SolidBrush(flatBgColor))
        //        {
        //            if (!_useFlatStyle)
        //            {
        //                g.FillPath(bgBrush, path);
        //            }
        //            else
        //            {
        //                g.FillPath(flatBgBrush, path);
        //            }
        //        }

        //        // 画边框
        //        using (Pen borderPen = new Pen(_buttonColor, 1))
        //        {
        //            // 笔触对齐设置为 Inset，让线条完全包裹在路径内部，防止半截露在外面变模糊
        //            borderPen.Alignment = PenAlignment.Inset;
        //            g.DrawPath(borderPen, path);
        //        }
        //    }

        //    // 3. 绘制图片和文字
        //    if (string.IsNullOrEmpty(Text) && Image == null) return;

        //    int imgWidth = 0;
        //    int imgHeight = 0;
        //    Rectangle imgRect = Rectangle.Empty;

        //    if (Image != null)
        //    {
        //        imgHeight = Math.Min(Image.Height, Height - 6);
        //        imgWidth = (int)(Image.Width * ((float)imgHeight / Image.Height));
        //        imgRect = new Rectangle(0, 0, imgWidth, imgHeight);
        //    }

        //    Size textSize = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);

        //    int totalContentWidth = imgWidth + (Image != null && !string.IsNullOrEmpty(Text) ? _imageTextSpacing : 0) + (string.IsNullOrEmpty(Text) ? 0 : textSize.Width);
        //    int startX = (Width - totalContentWidth) / 2;

        //    if (Image != null)
        //    {
        //        imgRect.X = startX;
        //        imgRect.Y = (Height - imgHeight) / 2;

        //        g.DrawImage(Image, imgRect);

        //        startX = imgRect.Right + _imageTextSpacing;
        //    }

        //    // 绘制文字
        //    if (!string.IsNullOrEmpty(Text))
        //    {
        //        if (Image == null)
        //        {
        //            //获取文字颜色，并判断是Flat样式还是普通样式
        //            Color cc = _useCustomTheme ? ForeColor : (_useFlatStyle ? _buttonColor : textColor);
        //            // 【优化 1】如果没有图片，绝对居中！
        //            // 直接让 TextRenderer 在整个按钮矩形内水平垂直居中，无视任何截断误差
        //            TextRenderer.DrawText(g, Text, Font, ClientRectangle, cc,
        //                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        //        }
        //        else
        //        {
        //            // 【优化 2】如果有图片，且图文混排
        //            // 给 startX 加上 0.5 的偏移修正（向上取整），防止左侧偏窄
        //            int adjustedStartX = startX + (int)Math.Ceiling((Width - totalContentWidth) % 2 / 2.0);

        //            // 构建一个专门给文字用的矩形框
        //            // 宽度给足，防止长文字被截断
        //            Rectangle textRect = new Rectangle(adjustedStartX, 0, Width - adjustedStartX, Height);

        //            TextRenderer.DrawText(g, Text, Font, textRect, textColor,
        //                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        //        }
        //    }
        //}
        protected override void OnPaint(PaintEventArgs pevent)
        {

            if (DesignMode)
            {
                System.Diagnostics.Debug.WriteLine($"[DESIGN OnPaint] Enabled={Enabled}");
            }
            Graphics g = pevent.Graphics;
            Color bgc = UseCustomTheme ? BackColor : ThemeManager.BackColor;
            g.Clear(bgc);

            // 【优化】开启最高质量的抗锯齿和合成模式
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // 1. 计算当前状态的颜色
            Color bgColor = UseCustomTheme ? _buttonColor : ThemeManager.PrimaryColor;
            Color flatBgColor = UseCustomTheme ? BackColor : FormHelp.AdjustBrightness(bgColor, 0.8F);
            Color textColor;
            if (_useFlatStyle)
            {
                textColor = UseCustomTheme ? _buttonColor : FormHelp.GetLightTheme(bgColor) ?FormHelp.AdjustBrightness(bgColor,-0.3f) : ThemeManager.PrimaryColor;
            }
            else
            {
                textColor = UseCustomTheme ? _buttonColor : FormHelp.GetForeColor(ThemeManager.PrimaryColor);
            }

             if (_isPressed)
            {
                bgColor = UseCustomTheme ? FormHelp.AdjustBrightness(_buttonColor, -0.15f) : FormHelp.AdjustBrightness(ThemeManager.PrimaryColor, -0.15F);
                flatBgColor = UseCustomTheme? FormHelp.AdjustBrightness(_buttonColor, 0.65f) : FormHelp.AdjustBrightness(ThemeManager.PrimaryColor, 0.65F);
            }
            else if (_isHover)
            {

                bgColor = UseCustomTheme ? FormHelp.AdjustBrightness(_buttonColor, -0.15f) : FormHelp.AdjustBrightness(ThemeManager.PrimaryColor, 0.15F);
                flatBgColor = UseCustomTheme ? FormHelp.AdjustBrightness(_buttonColor, 0.65f) : FormHelp.AdjustBrightness(ThemeManager.PrimaryColor, 0.75F);
            }
            if (!Enabled)
            {
                bgColor = flatBgColor = Color.FromArgb(200, 200, 200);
                textColor = Color.Gray;
            }

            // 2. 【核心优化：防毛边双层填充法】
            // 外圈：作为边框，占满整个控件
            Rectangle outerRect = new Rectangle(0, 0, Width, Height);
            // 内圈：向内缩进 1 像素，作为背景
            Rectangle innerRect = new Rectangle(borderWidth, borderWidth, Width - borderWidth * 2, Height - borderWidth * 2);

            // 内圈的圆角半径要稍微减小一点（因为你的Helper内部会除以2）
            int innerRadius = Math.Max(0, _cornerRadius - borderWidth);

            // 3. 生成外圈和内圈的圆角路径
            using (GraphicsPath outerPath = RectangleHelp.CreateRoundedRectanglePath(outerRect, _cornerRadius))
            using (GraphicsPath innerPath = RectangleHelp.CreateRoundedRectanglePath(innerRect, innerRadius))
            {
                // 步骤 A：先填满外圈，这就形成了绝对平滑的 1px 边框（无需画笔）
                using (SolidBrush borderBrush = new SolidBrush(bgColor))
                using (SolidBrush flatBgBrush = new SolidBrush(flatBgColor))
                {
                    if (borderWidth > 0)
                    {
                        g.FillPath(borderBrush, outerPath);
                    }
                    else
                    {
                        g.FillPath(flatBgBrush, outerPath);
                    }
                }

                // 步骤 B：再用背景色填满内圈，把中间挖空，留下外圈的边框线
                using (SolidBrush bgBrush = new SolidBrush(bgColor))
                using (SolidBrush flatBgBrush = new SolidBrush(flatBgColor))
                {
                    if (!_useFlatStyle)
                    {
                        g.FillPath(bgBrush, innerPath);
                    }
                    else
                    {
                        if (borderWidth > 0) g.FillPath(flatBgBrush, innerPath);
                    }
                }
            }

            // 4. 绘制图片和文字
            if (string.IsNullOrEmpty(Text) && Image == null) return;

            int imgWidth = 0;
            int imgHeight = 0;
            Rectangle imgRect = Rectangle.Empty;

            if (Image != null)
            {
                imgHeight = Math.Min(Image.Height, Height - 6);
                imgWidth = (int)(Image.Width * ((float)imgHeight / Image.Height));
                imgRect = new Rectangle(0, 0, imgWidth, imgHeight);
            }

            Size textSize = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);

            int totalContentWidth = imgWidth + (Image != null && !string.IsNullOrEmpty(Text) ? _imageTextSpacing : 0) + (string.IsNullOrEmpty(Text) ? 0 : textSize.Width);
            int startX = (Width - totalContentWidth) / 2;

            if (Image != null)
            {
                imgRect.X = startX;
                imgRect.Y = (Height - imgHeight) / 2;

                g.DrawImage(Image, imgRect);

                startX = imgRect.Right + _imageTextSpacing;
            }

            // 5. 绘制文字
            if (!string.IsNullOrEmpty(Text))
            {
                
                if (Image == null)
                {
                    // 直接让 TextRenderer 在整个按钮矩形内水平垂直居中
                    TextRenderer.DrawText(g, Text, Font, ClientRectangle, textColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                }
                else
                {
                    // 如果有图片，且图文混排
                    int adjustedStartX = startX + (int)Math.Ceiling((Width - totalContentWidth) % 2 / 2.0);

                    Rectangle textRect = new Rectangle(adjustedStartX, 0, Width - adjustedStartX, Height);

                    TextRenderer.DrawText(g, Text, Font, textRect, textColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                }
            }
        }
    }
}