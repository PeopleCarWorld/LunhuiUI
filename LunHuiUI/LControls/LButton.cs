using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LThemes;
using LunHuiUI.LEventArgs; // 确保引用了 ImageHelper 和 FormHelp
using LunHuiUI.LControlsBase;
using System.ComponentModel.Design;
using System.Drawing.Text;
using System.Diagnostics;
using LunHuiUI.LHelps;

namespace LunHuiUI.LControls
{

    [DesignerCategory("Code")]
    public class LButton : LControl
    {
        #region 自定义属性

        private bool useFlatStyle = false;//是否使用Flat样式
        /// <summary>
        /// 是否使用Flat样式
        /// </summary>
        [Category("LButton外观")]
        [Description("是否使用Flat样式"), DefaultValue(false)]
        public bool UseFlatStyle
        {
            get {
                return useFlatStyle;
            }
            set
            {
                useFlatStyle = value;
                Invalidate();
            }
        }
        #endregion

        // 跟踪鼠标状态
        private bool _isHover = false;
        private bool _isPressed = false;

        public LButton()
        {

        }
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }
        #region 属性
        private int shadowMargin = 4;
        /// <summary>
        /// 为控件阴影所留的边距大小
        /// </summary>
        [Category("LButton外观")]
        [Description("为控件阴影所留的边距大小")]
        [DefaultValue(4)]
        public int ShadowMargin
        {
            get => shadowMargin;
            set
            {
                shadowMargin = value;
                RebuildShadowCache();
                Invalidate();
            }
        }

        private bool showShadow = true;
        /// <summary>
        /// 是否显示控件阴影
        /// </summary>
        [Category("LButton外观")]
        [Description("是否显示控件阴影")]
        [DefaultValue(true)]
        public bool ShowShadow
        {
            get => showShadow;
            set
            {
                showShadow = value;
                RebuildShadowCache();
                Invalidate();
            }
        }

        public override int CornerRadius
        {
            get => base.CornerRadius; set
            {
                base.CornerRadius = value;
                RebuildShadowCache();
                Invalidate();
            }
        }
        #endregion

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
        private Bitmap _shadowCache;

        private void RebuildShadowCache()
        {
            _shadowCache?.Dispose();
            _shadowCache = null;

            if (!ShowShadow || ShadowMargin <= 0 || Width <= 0 || Height <= 0)
                return;

            _shadowCache = LShadowHelp.BuildShadowBitmap(
                new Rectangle(0, 0, Width, Height),
                CornerRadius,
                ShadowMargin,
                Color.FromArgb(20, 0, 0, 0));
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RebuildShadowCache();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            Color bgc = UseCustomTheme ? BackColor : LThemeManager.BackColor;
            g.Clear(bgc);

            // 【优化】开启最高质量的抗锯齿和合成模式
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 绘制阴影
            if (ShowShadow && ShadowMargin > 0 && _shadowCache != null && !useFlatStyle)
            {
                g.DrawImage(_shadowCache, 0, 0);
            }


            g.CompositingQuality = CompositingQuality.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // 计算当前状态的颜色
            Color bgColor;
            Color flatBgColor;
            Color textColor; 
            if (Disabled)
            {
                bgColor = flatBgColor = UseCustomTheme ? DisabledColor : LThemeManager.DisabledColor;
                textColor = UseCustomTheme ? FormHelp.GetForeColor(bgColor) : LThemeManager.DisabledForeColor;
            }
            else
            {
                bgColor = UseCustomTheme ? BorderColor : LThemeManager.PrimaryColor;
                flatBgColor = UseCustomTheme ? BackColor : FormHelp.AdjustBrightness(bgColor, 0.8F);
                if (useFlatStyle)
                {
                    textColor = UseCustomTheme ? BorderColor : FormHelp.GetLightTheme(bgColor) ? FormHelp.AdjustBrightness(bgColor, -0.3f) : LThemeManager.PrimaryColor;
                }
                else
                {
                    textColor = UseCustomTheme ? ForeColor : FormHelp.GetForeColor(LThemeManager.PrimaryColor);
                }

                if (_isPressed)
                {
                    bgColor = UseCustomTheme ? FormHelp.AdjustBrightness(BorderColor, -0.15f) : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, -0.15F);
                    flatBgColor = UseCustomTheme ? FormHelp.AdjustBrightness(BorderColor, 0.65f) : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.65F);
                }
                else if (_isHover)
                {
                    bgColor = UseCustomTheme ? FormHelp.AdjustBrightness(BorderColor, -0.15f) : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.15F);
                    flatBgColor = UseCustomTheme ? FormHelp.AdjustBrightness(BorderColor, 0.65f) : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.75F);
                }
            }


            //MessageBox.Show(Disabled.ToString());
            // 防毛边双层填充法
            // 外圈：作为边框，占满整个控件
            Rectangle outerRect = new Rectangle(shadowMargin, shadowMargin, Width - shadowMargin * 2, Height - shadowMargin * 2);
            // 内圈：向内缩进 边框宽度的像素，作为背景

            int bdWidth = ShowBorder ? BorderWidth : 0;
            Rectangle innerRect = new Rectangle(bdWidth + shadowMargin, bdWidth + shadowMargin, Width - bdWidth * 2 - shadowMargin * 2, Height - bdWidth * 2 - shadowMargin * 2);

            // 内圈的圆角半径要稍微减小一点（因为你的Helper内部会除以2）
            int innerRadius = Math.Max(0, CornerRadius - BorderWidth);

            // 生成外圈和内圈的圆角路径
            using (GraphicsPath outerPath = RectangleHelp.CreateRoundedRectanglePath(outerRect, CornerRadius))
            using (GraphicsPath innerPath = RectangleHelp.CreateRoundedRectanglePath(innerRect, innerRadius))
            {
                // 先填满外圈，这就形成了绝对平滑的 1px 边框（无需画笔）
                using (SolidBrush borderBrush = new SolidBrush(bgColor))
                using (SolidBrush flatBgBrush = new SolidBrush(flatBgColor))
                {
                    if (BorderWidth > 0)
                    {
                        g.FillPath(borderBrush, outerPath);
                    }
                    else
                    {
                        g.FillPath(flatBgBrush, outerPath);
                    }
                }

                // 再用背景色填满内圈，把中间挖空，留下外圈的边框线
                using (SolidBrush bgBrush = new SolidBrush(bgColor))
                using (SolidBrush flatBgBrush = new SolidBrush(flatBgColor))
                {
                    if (!useFlatStyle)
                    {
                        g.FillPath(bgBrush, innerPath);
                    }
                    else
                    {
                        if (BorderWidth > 0) g.FillPath(flatBgBrush, innerPath);
                    }
                }
            }

            // 绘制文字
            if (!string.IsNullOrEmpty(Text))
            {

                // 直接让 TextRenderer 在整个按钮矩形内水平垂直居中
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }
        }

        /// <summary>
        /// 检索适合控件的矩形区域的大小。
        /// </summary>
        /// <param name="proposedSize">控件的自定义大小的区域。</param>
        /// <returns>类型为 System.Drawing.Size 的有序对，表示矩形的宽度和高度。</returns>
        public override Size GetPreferredSize(Size proposedSize)
        {
            if (!AutoSize || string.IsNullOrEmpty(Text))
                return base.GetPreferredSize(proposedSize);

            int marginLeft = BorderWidth + Padding.Left;
            int marginTop = BorderWidth + Padding.Top;
            int marginRight = BorderWidth + Padding.Right;
            int marginBottom = BorderWidth + Padding.Bottom;

            // 计算文本可用的最大宽度（如果设置了 MaximumSize.Width）
            int maxAvailableWidth = int.MaxValue;
            if (MaximumSize.Width > 0)
            {
                maxAvailableWidth = MaximumSize.Width - marginLeft - marginRight;
                if (maxAvailableWidth <= 0) maxAvailableWidth = 1; // 防御性处理
            }

            Size textSize = TextRenderer.MeasureText(Text, Font,
                new Size(maxAvailableWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

            int w = textSize.Width + marginLeft + marginRight;
            int h = textSize.Height + marginTop + marginBottom + shadowMargin * 2;

            // 最终宽度不能超过 MaximumSize.Width
            if (MaximumSize.Width > 0 && w > MaximumSize.Width)
            {
                w = MaximumSize.Width;
            }

            return new Size(w, h);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _shadowCache.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}