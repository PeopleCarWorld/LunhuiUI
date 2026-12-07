using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LHelps;
using LunHuiUI.LControlsBase;
using LunHuiUI.LThemes;

namespace LunHuiUI.LControls
{
    [DesignerCategory("Code")]
    public class LRichTextBox : LContainerControl
    {
        // 【核心修复 1】：拦截原生 RichTextBox 绘制，直接在它自己身上画水印
        private class InnerRichTextBox : RichTextBox
        {
            public Action<Graphics> OnCustomPaint { get; set; }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                // 0xF 是 WM_PAINT 消息
                if (m.Msg == 0xF)
                {
                    using (Graphics g = Graphics.FromHwnd(Handle))
                    {
                        OnCustomPaint?.Invoke(g);
                    }
                }
            }
        }

        private InnerRichTextBox _innerRichTextBox;
        private int _cornerRadius = 4;
        private bool _isFocused = false;

        // 属性重命名
        private string _waterMarkText = "";
        private Color _waterMarkColor = Color.Gray;
        private Color _borderColor = ThemeManager.PrimaryColor;
        private Color _focusBorderColor = ThemeManager.PrimaryColor;

        private int borderWidth = 1;
        #region 属性定义
        [Category("LRichTextBox外观")]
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
        [Category("LRichTextBox外观")]
        [Description("未聚焦时的边框颜色")]
        public Color BorderColor { get => _borderColor; set => _borderColor = value; }
        [Category("LRichTextBox外观")]
        [Description("聚焦时的边框颜色")]
        public Color FocusBorderColor
        {
            get => _focusBorderColor;
            set { _focusBorderColor = value; Invalidate(); }
        }

        [Category("LRichTextBox行为")]
        [Description("当输入框为空时显示的水印文字")]
        public string WaterMarkText
        {
            get => _waterMarkText;
            set { _waterMarkText = value; _innerRichTextBox?.Invalidate(); Invalidate(); }
        }

        [Category("LRichTextBox行为")]
        [Description("水印文字的颜色")]
        public Color WaterMarkColor
        {
            get => _waterMarkColor;
            set { _waterMarkColor = value; _innerRichTextBox?.Invalidate(); Invalidate(); }
        }

        [Browsable(true)]
        [Category("LRichTextBox行为")]
        [Description("输入框内的文本")]
        public override string Text
        {
            get => _innerRichTextBox.Text;
            set
            {
                _innerRichTextBox.Text = value;
                Invalidate();
            }
        }

        [Browsable(true)]
        [Category("LRichTextBox行为")]
        public bool ReadOnly
        {
            get => _innerRichTextBox.ReadOnly;
            set => _innerRichTextBox.ReadOnly = value;
        }

        [Browsable(true)]
        [Category("LRichTextBox行为")]
        public RichTextBoxScrollBars ScrollBars
        {
            get => _innerRichTextBox.ScrollBars;
            set => _innerRichTextBox.ScrollBars = value;
        }

        [Browsable(true)]
        [Category("LRichTextBox行为")]
        public bool DetectUrls
        {
            get => _innerRichTextBox.DetectUrls;
            set => _innerRichTextBox.DetectUrls = value;
        }

        [Browsable(true)]
        [Category("LRichTextBox行为")]
        public Color SelectionColor
        {
            get => _innerRichTextBox.SelectionColor;
            set => _innerRichTextBox.SelectionColor = value;
        }

        public new event EventHandler TextChanged
        {
            add { _innerRichTextBox.TextChanged += value; }
            remove { _innerRichTextBox.TextChanged -= value; }
        }
        #endregion

        public LRichTextBox()
        {
            _innerRichTextBox = new InnerRichTextBox();
            _innerRichTextBox.OnCustomPaint = DrawWaterMark; // 绑定自定义水印绘制
            _innerRichTextBox.BorderStyle = BorderStyle.None;
            _innerRichTextBox.BackColor = Color.White;
            _innerRichTextBox.ForeColor = Color.Black;
            _innerRichTextBox.ScrollBars = RichTextBoxScrollBars.Vertical;

            // 焦点和文本变化触发内部重绘，确保水印刷新
            _innerRichTextBox.GotFocus += (s, e) => { _isFocused = true; _innerRichTextBox.Invalidate(); Invalidate(); };
            _innerRichTextBox.LostFocus += (s, e) => { _isFocused = false; _innerRichTextBox.Invalidate(); Invalidate(); };
            _innerRichTextBox.TextChanged += (s, e) => { _innerRichTextBox.Invalidate(); Invalidate(); };

            this.Controls.Add(_innerRichTextBox);

            this.Padding = new Padding(0);
            this.BackColor = Color.White;
            this.DoubleBuffered = true;
        }

        private const int SafeMargin = 8;

        private void UpdateInnerBounds()
        {
            if (_innerRichTextBox == null) return;

            int w = Math.Max(0, ClientSize.Width - (SafeMargin * 2));
            int h = Math.Max(0, ClientSize.Height - (SafeMargin * 2));

            _innerRichTextBox.SetBounds(SafeMargin, SafeMargin, w, h);
        }
        ///<summary>
        ///使用 TextRenderer 在内部 RichTextBox 上绘制水印
        ///</summary>
        private void DrawWaterMark(Graphics g)
        {
            if (string.IsNullOrEmpty(_innerRichTextBox.Text) && !_isFocused && !string.IsNullOrEmpty(_waterMarkText))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                // RichTextBox 是多行，水印靠左上对齐
                Point drawPoint = new Point(1, 1);

                TextRenderer.DrawText(g, _waterMarkText, this.Font, drawPoint, _waterMarkColor,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding);
            }
        }
        ///<summary>
        ///点击边缘区域时强制 LRichTextBox 获取焦点，让内部失去焦点从而显示水印
        ///</summary>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (!_innerRichTextBox.Bounds.Contains(e.Location))
            {
                this.Focus();
            }
            base.OnMouseDown(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateInnerBounds(); // 使用纯物理坐标计算，彻底移除 Region 裁剪
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = ClientSize.Width;
            int h = ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            // 完全保留你的主题色计算逻辑
            Color bgColor = UseCustomTheme ? this.BackColor : ThemeManager.BackColor;
            Color textColor = UseCustomTheme ? this.ForeColor :ThemeManager.ForeColor;

            Color currentBorderColor;
            if (_isFocused)
            {
                currentBorderColor = UseCustomTheme ? _focusBorderColor : ThemeManager.PrimaryColor;
            }
            else
            {
                currentBorderColor = UseCustomTheme ? _borderColor : FormHelp.AdjustBrightness(ThemeManager.PrimaryColor, 0.5f);
            }

            // 尺寸严格使用 (w-1, h-1)，确保右边和底部线条绝对画在控件内部
            Rectangle outerRect = new Rectangle(0, 0, w - 1, h - 1);
            Rectangle innerRect = new Rectangle(borderWidth, borderWidth, w - borderWidth * 3, h - borderWidth * 3);
            int innerRadius = Math.Max(0, _cornerRadius - 1);

            using (GraphicsPath outerPath = RectangleHelp.CreateRoundedRectanglePath(outerRect, _cornerRadius))
            using (GraphicsPath innerPath = RectangleHelp.CreateRoundedRectanglePath(innerRect, innerRadius))
            {
                // 画外圈（边框色）
                using (SolidBrush borderBrush = new SolidBrush(currentBorderColor))
                    g.FillPath(borderBrush, outerPath);
                
                // 画内圈（背景色）
                using (SolidBrush bgBrush = new SolidBrush(bgColor))
                {
                    g.FillPath(bgBrush, innerPath);
                }

                using (Pen p = new Pen(currentBorderColor, borderWidth)) 
                {
                    g.DrawPath(p, outerPath);
                }
            }

            // 同步内部颜色
            _innerRichTextBox.BackColor = bgColor;
            _innerRichTextBox.ForeColor = textColor;
        }

        public override void OnThemeChanged()
        {
            base.OnThemeChanged();

            // 完全保留你的主题联动逻辑
            if (!UseCustomTheme)
            {
                _innerRichTextBox.BackColor = this.BackColor = UseCustomTheme ? this.BackColor : ThemeManager.BackColor;
                _innerRichTextBox.ForeColor = this.ForeColor = UseCustomTheme ? this.ForeColor : ThemeManager.ForeColor;
                _borderColor = UseCustomTheme ? this.BackColor : ThemeManager.PrimaryColor;
                _innerRichTextBox.Invalidate(); // 主题切换时通知内部刷新水印颜色
                this.Invalidate();
            }

        }
    }
}