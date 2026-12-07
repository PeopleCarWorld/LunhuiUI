using LunHuiUI.LHelps;
using LunHuiUI.LControlsBase;
using LunHuiUI.LThemes;
using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LunHuiUI.LControls
{
    public class LLabel : LControl
    {
        private ContentAlignment _textAlign = ContentAlignment.MiddleCenter;
        private bool showBorder = true;
        private Color borderColor = ThemeManager.PrimaryColor;
        private int _cornerRadius = 4;

        private bool _autoSizing = true;

        protected override Control.ControlCollection CreateControlsInstance()
        {
            return new ReadOnlyControlCollection(this, true);
        }

        public LLabel()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            if (!UseCustomTheme)
            {
                BackColor = Color.White;
            }
        }

        [Category("Layout")]
        [Description("是否自动适配内容大小；true 时设计器禁用缩放手柄")]
        [DefaultValue(true)]
        [Browsable(true)]
        public bool AutoSizing
        {
            get => _autoSizing;
            set
            {
                if (_autoSizing == value) return;
                _autoSizing = value;
                ApplyAutoSizing();
                Invalidate();
            }
        }

        private bool ShouldSerializeAutoSizing()
        {
            return _autoSizing != true;
        }

        private void ResetAutoSizing()
        {
            AutoSizing = true;
        }

        #region 属性

        [Category("Layout")]
        [Description("控件最大尺寸，配合 AutoSizing 可实现自动换行")]
        public override Size MaximumSize
        {
            get => base.MaximumSize;
            set
            {
                base.MaximumSize = value;
                ApplyAutoSizing();
                Invalidate();
            }
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Image BackgroundImage
        {
            get => base.BackgroundImage;
            set => base.BackgroundImage = value;
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override ImageLayout BackgroundImageLayout
        {
            get => base.BackgroundImageLayout;
            set => base.BackgroundImageLayout = value;
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new event EventHandler BackgroundImageChanged;

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new event EventHandler BackgroundImageLayoutChanged;

        [Category("LLabel外观")]
        [Description("文字对齐方式，AutoSizing=true时该属性无效")]
        [DefaultValue(ContentAlignment.MiddleCenter), Browsable(true)]
        public ContentAlignment TextAlign
        {
            get => _textAlign;
            set
            {
                _textAlign = value;
                Invalidate();
            }
        }

        private int borderWidth = 1;
        [Category("LLabel外观")]
        [Description("边框宽度")]
        [DefaultValue(1), Browsable(true)]
        public int BorderWidth
        {
            get { return borderWidth; }
            set
            {
                if (borderWidth == value) return;
                borderWidth = Math.Max(0, value);
                ApplyAutoSizing();
                Invalidate();
            }
        }

        [Category("LLabel外观")]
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

        [Category("LLabel外观")]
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

        [Category("LLabel外观")]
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

        #region AutoSizing逻辑
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (!DesignMode && _autoSizing)
            {
                base.SetBoundsCore(x, y, PreferredSize.Width, PreferredSize.Height, specified & BoundsSpecified.Location);
            }
            else
            {
                base.SetBoundsCore(x, y, width, height, specified);
            }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (!_autoSizing || string.IsNullOrEmpty(Text))
                return base.GetPreferredSize(proposedSize);

            int marginLeft = borderWidth + Padding.Left;
            int marginTop = borderWidth + Padding.Top;
            int marginRight = borderWidth + Padding.Right;
            int marginBottom = borderWidth + Padding.Bottom;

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
            int h = textSize.Height + marginTop + marginBottom;

            // 最终宽度不能超过 MaximumSize.Width
            if (MaximumSize.Width > 0 && w > MaximumSize.Width)
            {
                w = MaximumSize.Width;
            }

            return new Size(w, h);
        }

        /// <summary>
        /// 统一处理尺寸更新逻辑：兼容运行时和设计器
        /// </summary>
        private void ApplyAutoSizing()
        {
            if (!_autoSizing) return;

            if (DesignMode)
            {
                var changeService = GetService(typeof(IComponentChangeService)) as IComponentChangeService;
                var pref = PreferredSize;
                this.SetBounds(this.Left, this.Top, pref.Width, pref.Height);
                changeService?.OnComponentChanged(this, null, null, null);
            }
            else
            {
                var pref = PreferredSize;
                this.SetBounds(this.Left, this.Top, pref.Width, pref.Height);
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            ApplyAutoSizing();
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            ApplyAutoSizing();
            Invalidate();
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            ApplyAutoSizing();
            Invalidate();
        }

        #endregion

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bgc = UseCustomTheme ? BackColor : ThemeManager.BackColor;
            Color bColor = UseCustomTheme ? borderColor : ThemeManager.PrimaryColor;
            Color fColor = UseCustomTheme ? ForeColor : FormHelp.GetForeColor(bgc);

            g.Clear(BackColor);
            Rectangle rect = new Rectangle(0, 0, Width, Height);

            using (Pen p = new Pen(bColor, borderWidth))
            using (SolidBrush b = new SolidBrush(bgc))
            using (GraphicsPath fillPath = RectangleHelp.CreateRoundedRectanglePath(rect, _cornerRadius))
            {
                // 背景填充
                g.FillPath(b, fillPath);

                if (showBorder && borderWidth > 0)
                {
                    Rectangle borderRect = new Rectangle(
                        borderWidth / 2,
                        borderWidth / 2,
                        rect.Width - borderWidth,
                        rect.Height - borderWidth);

                    using (GraphicsPath borderPath = RectangleHelp.CreateRoundedRectanglePath(borderRect, _cornerRadius))
                    {
                        g.DrawPath(p, borderPath);
                    }
                }
            }

            if (string.IsNullOrEmpty(Text))
                return;

            Rectangle textRect = new Rectangle(
                borderWidth + Padding.Left,
                borderWidth + Padding.Top,
                Width - borderWidth * 2 - Padding.Left - Padding.Right,
                Height - borderWidth * 2 - Padding.Top - Padding.Bottom);

            if (textRect.Width > 0 && textRect.Height > 0)
            {
                TextFormatFlags flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;

                // 如果 AutoSizing 为 true，保持原来的默认行为（顶部垂直对齐，水平居中）
                if (_autoSizing)
                {
                    flags |= TextFormatFlags.Top | TextFormatFlags.HorizontalCenter;
                }
                else
                {
                    // 如果 AutoSizing 为 false，则应用九宫格 TextAlign 对齐方式
                    switch (_textAlign)
                    {
                        case ContentAlignment.TopLeft:
                            flags |= TextFormatFlags.Top | TextFormatFlags.Left; break;
                        case ContentAlignment.TopCenter:
                            flags |= TextFormatFlags.Top | TextFormatFlags.HorizontalCenter; break;
                        case ContentAlignment.TopRight:
                            flags |= TextFormatFlags.Top | TextFormatFlags.Right; break;

                        case ContentAlignment.MiddleLeft:
                            flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.Left; break;
                        case ContentAlignment.MiddleCenter:
                            flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter; break;
                        case ContentAlignment.MiddleRight:
                            flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.Right; break;

                        case ContentAlignment.BottomLeft:
                            flags |= TextFormatFlags.Bottom | TextFormatFlags.Left; break;
                        case ContentAlignment.BottomCenter:
                            flags |= TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter; break;
                        case ContentAlignment.BottomRight:
                            flags |= TextFormatFlags.Bottom | TextFormatFlags.Right; break;

                        default:
                            flags |= TextFormatFlags.Top | TextFormatFlags.Left; break;
                    }
                }

                TextRenderer.DrawText(g, Text, Font, textRect, fColor, flags);
            }
        }
    }
}