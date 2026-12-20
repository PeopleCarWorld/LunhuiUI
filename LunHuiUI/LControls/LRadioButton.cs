using LunHuiUI.LControlsBase;
using LunHuiUI.LHelps;
using LunHuiUI.LThemes;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LunHuiUI.LControls
{
    [DefaultEvent("CheckedChanged")]
    [DefaultProperty("Checked")]
    public partial class LRadioButton : LControl
    {
        public LRadioButton()
        {
            this.Size = new Size(156, 31);
            UpdateCircleRect();
            ShowBorder = false;
            if (!UseCustomTheme)
            {
                circleColor = LThemeManager.PrimaryColor;
            }
        }

        #region 重写的方法
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (Disabled || !Enabled) return;

            if (e.Button == MouseButtons.Left)
            {
                Checked = true;
            }
        }

        protected override void OnAutoSizeChanged(EventArgs e)
        {
            base.OnAutoSizeChanged(e);
            UpdateCircleRect();
        }

        public override void OnThemeChanged()
        {
            if (!UseCustomTheme)
            {
                circleColor = LThemeManager.PrimaryColor;
            }
            base.OnThemeChanged();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            UpdateCircleRect();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateCircleRect();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            UpdateCircleRect();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }
        #endregion

        #region 事件
        [Category("Action")]
        [Description("Checked状态发生变化时触发")]
        public event EventHandler CheckedChanged;
        protected virtual void OnCheckedChanged(EventArgs e)
        {
            CheckedChanged?.Invoke(this, e);
        }
        #endregion

        #region 属性

        [DefaultValue(false)]
        public override bool ShowBorder
        {
            get => base.ShowBorder;
            set
            {
                base.ShowBorder = value;
            }
        }

        // 文字对齐方式（AutoSize=false 时生效，属性名与原生 RadioButton 一致）
        private ContentAlignment _textAlign = ContentAlignment.MiddleLeft;
        [Category("LRadioButton外观")]
        [Description("文字对齐方式，AutoSize=false时生效"), DefaultValue(ContentAlignment.MiddleLeft)]
        public ContentAlignment TextAlign
        {
            get => _textAlign;
            set
            {
                _textAlign = value;
                Invalidate();
            }
        }

        // 选择框宽度跟随文字高度（与 AutoSize 无关）
        private int circleWidth => GetTextHeight();

        [Category("LControl外观")]
        [Description("选择框的大小（自动跟随文字高度）")]
        [Browsable(false)]
        public int CircleWidth
        {
            get => circleWidth;
        }

        private Color circleColor = LThemeManager.PrimaryColor;
        [Category("LControl外观")]
        [Description("选择框的颜色")]
        [DefaultValue(typeof(Color), "30,136,229")]
        public Color CircleColor
        {
            get => circleColor;
            set
            {
                circleColor = value;
                Invalidate();
            }
        }

        private int circleMargin = 5;
        [Browsable(true)]
        [Category("LRadioButton外观")]
        [Description("选择框的左边距以及选择框与文字的间距"), DefaultValue(5)]
        public int CircleMargin
        {
            get => circleMargin;
            set
            {
                circleMargin = Math.Max(0, value);
                UpdateCircleRect();
                ApplyAutoSizing();
                Invalidate();
            }
        }

        private bool _checked = false;//是否选中
        [Browsable(true)]
        [Category("LRadioButton外观")]
        [Description("是否选中"), DefaultValue(false)]
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                if (value)
                {
                    var parent = Parent;
                    if (parent != null)
                    {
                        foreach (Control item in parent.Controls)
                        {
                            if (item is LRadioButton other && other != this)
                            {
                                other.Checked = false;
                            }
                        }
                    }
                }
                _checked = value;
                OnCheckedChanged(new EventArgs());
                Invalidate();
            }
        }

        private bool useLightBg = false;
        [Browsable(true)]
        [Category("LRadioButton外观")]
        [Description("是否使用亮色背景"), DefaultValue(false)]
        public bool UseLightBg
        {
            get { return useLightBg; }
            set
            {
                useLightBg = value;
                Invalidate();
            }
        }
        #endregion

        #region 字段
        private Rectangle circleRect;//获取圆形选择框区域
        private Rectangle textRect;//文字区域
        #endregion

        #region 内部辅助
        private int GetTextHeight()
        {
            return Math.Max(4, (int)Math.Round(Font.Height * 0.75));
        }

        private void UpdateCircleRect()
        {
            int width = circleWidth;
            int x = BorderWidth + Padding.Left + circleMargin;

            // 无论 AutoSize 为 true 还是 false，选择框始终在控件高度上垂直居中
            int circleY = (ClientSize.Height - width) / 2;
            circleRect = new Rectangle(x, circleY, width, width);
        }

        private TextFormatFlags GetTextFormatFlags()
        {
            TextFormatFlags flags = TextFormatFlags.WordBreak |
                                    TextFormatFlags.TextBoxControl |
                                    TextFormatFlags.NoPadding;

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
                    flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.Left; break;
            }

            return flags;
        }
        #endregion

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bgColor = useLightBg ? FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.97F) : UseCustomTheme ? BackColor : LThemeManager.BackColor;
            g.Clear(bgColor);

            if (ShowBorder) base.DrawBorder(g, e.ClipRectangle);

            Color cColor;
            Color textColor;
            if (Disabled)
            {
                cColor = DisabledColor;
                textColor = DisabledColor;
            }
            else
            {
                cColor = UseCustomTheme ? circleColor : LThemeManager.PrimaryColor;
                textColor = UseCustomTheme ? ForeColor : LThemeManager.ForeColor;
            }

            // 画选择框
            using (GraphicsPath path = RectangleHelp.CreateRoundedRectanglePath(circleRect, circleRect.Width))
            using (Brush bb = new SolidBrush(cColor))
            using (Pen p = new Pen(cColor, 2))
            {
                g.DrawPath(p, path);
                if (_checked)
                {
                    int innerPadding = Math.Max(1, circleRect.Width / 5);
                    int innerSize = Math.Max(1, circleRect.Width - innerPadding * 2);
                    Rectangle innerCircleRect = new Rectangle(
                        circleRect.Left + innerPadding,
                        circleRect.Top + innerPadding,
                        innerSize,
                        innerSize);
                    using (GraphicsPath innerPath = RectangleHelp.CreateRoundedRectanglePath(innerCircleRect, innerCircleRect.Height))
                    {
                        g.FillPath(bb, innerPath);
                    }
                }
            }

            // 文字区域
            int textX = circleRect.Right + circleMargin;
            int availableWidth = Math.Max(1, ClientSize.Width - textX - BorderWidth - Padding.Right);
            int availableHeight = Math.Max(1, ClientSize.Height - BorderWidth * 2 - Padding.Top - Padding.Bottom);
            int textY = BorderWidth + Padding.Top;

            textRect = new Rectangle(textX, textY, availableWidth, availableHeight);

            TextFormatFlags flags;
            if (AutoSize)
            {
                // AutoSize=true：单行、水平居中、垂直居中
                Size textSize = TextRenderer.MeasureText(
                    Text, Font, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

                int singleTextY = (ClientSize.Height - textSize.Height) / 2;
                Rectangle singleRect = new Rectangle(textX, singleTextY, textSize.Width, textSize.Height);

                flags = TextFormatFlags.SingleLine |
                        TextFormatFlags.HorizontalCenter |
                        TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPadding;

                TextRenderer.DrawText(g, Text, Font, singleRect, textColor, flags);
            }
            else
            {
                // AutoSize=false：支持换行，并按 TextAlign 对齐
                flags = GetTextFormatFlags();
                TextRenderer.DrawText(g, Text, Font, textRect, textColor, flags);
            }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (!AutoSize || string.IsNullOrEmpty(Text))
                return base.GetPreferredSize(proposedSize);

            int marginLeft = BorderWidth + Padding.Left;
            int marginTop = BorderWidth + Padding.Top;
            int marginRight = BorderWidth + Padding.Right;
            int marginBottom = BorderWidth + Padding.Bottom;

            int maxAvailableWidth = int.MaxValue;
            if (MaximumSize.Width > 0)
            {
                maxAvailableWidth = MaximumSize.Width - marginLeft - marginRight;
                if (maxAvailableWidth <= 0) maxAvailableWidth = 1;
            }

            Size textSize = TextRenderer.MeasureText(
                Text,
                Font,
                new Size(maxAvailableWidth, int.MaxValue),
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            // 左边距 + 圆圈 + 间距 + 文字
            int textX = circleMargin + circleWidth + circleMargin;
            int w = textX + textSize.Width + marginRight;
            int h = Math.Max(circleWidth, textSize.Height) + marginTop + marginBottom;

            if (MaximumSize.Width > 0 && w > MaximumSize.Width)
                w = MaximumSize.Width;

            return new Size(w, h);
        }
    }
}