using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LHelps;
using LunHuiUI.LThemes;
using LunHuiUI.LControlsBase;

namespace LunHuiUI.LControls
{
    [DesignerCategory("Code")]
    public class LTextBox : LContainerControl
    {
        // 【核心修复 1】：使用内部类拦截原生 TextBox 的绘制消息
        private class InnerTextBox : TextBox
        {
            public Action<Graphics> OnCustomPaint { get; set; }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                // 0xF 是 WM_PAINT 消息，表示系统已经画完了原生文本框
                if (m.Msg == 0xF)
                {
                    using (Graphics g = Graphics.FromHwnd(Handle))
                    {
                        OnCustomPaint?.Invoke(g);
                    }
                }
            }
        }

        private InnerTextBox _innerTextBox;
        private int _cornerRadius = 4;
        private bool _isFocused = false;

        // 属性重命名
        private string _waterMarkText = "";
        private Color _waterMarkColor = Color.Gray;
        private Color _borderColor = ThemeManager.PrimaryColor;
        private Color _focusBorderColor = ThemeManager.PrimaryColor;
        private int borderWidth = 1;

        #region 属性定义
        [Category("LTextBox外观")]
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

        [Category("LTextBox外观")]
        [Description("未聚焦时的边框颜色")]
        public Color BorderColor
        {
            get { return _borderColor; }
            set
            {
                _borderColor = value;
                Invalidate();
            }
        }



        [Category("LTextBox外观")]
        [Description("聚焦时的边框颜色")]
        public Color FocusBorderColor
        {
            get => _focusBorderColor;
            set { _focusBorderColor = value; Invalidate(); }
        }

        // 属性重命名
        [Category("LTextBox行为")]
        [Description("当输入框为空时显示的水印文字")]
        public string WaterMarkText
        {
            get => _waterMarkText;
            set { _waterMarkText = value; _innerTextBox?.Invalidate(); Invalidate(); }
        }

        [Category("LTextBox行为")]
        [Description("水印文字的颜色")]
        public Color WaterMarkColor
        {
            get => _waterMarkColor;
            set { _waterMarkColor = value; _innerTextBox?.Invalidate(); Invalidate(); }
        }

        [Browsable(true)]
        [Category("LTextBox行为")]
        public override string Text
        {
            get => _innerTextBox.Text;
            set { _innerTextBox.Text = value; Invalidate(); }
        }

        [Browsable(true)]
        [Category("LTextBox行为")]
        public int MaxLength
        {
            get => _innerTextBox.MaxLength;
            set => _innerTextBox.MaxLength = value;
        }

        [Browsable(true)]
        [Category("LTextBox行为")]
        public char PasswordChar
        {
            get => _innerTextBox.PasswordChar;
            set => _innerTextBox.PasswordChar = value;
        }

        private bool _multiline = false;
        [Browsable(true)]
        [Category("LTextBox行为")]
        public bool Multiline
        {
            get => _multiline;
            set
            {
                if (_multiline == value) return;
                _multiline = value;
                _innerTextBox.Multiline = value;
                _innerTextBox.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;

                if (!_multiline) Height = GetPreferredSize(Size).Height;

                UpdateInnerBounds();
                Invalidate();
            }
        }

        public new event EventHandler TextChanged
        {
            add { _innerTextBox.TextChanged += value; }
            remove { _innerTextBox.TextChanged -= value; }
        }
        #endregion

        public LTextBox()
        {
            _innerTextBox = new InnerTextBox();
            _innerTextBox.OnCustomPaint = DrawWaterMark; // 绑定自定义水印绘制
            _innerTextBox.BorderStyle = BorderStyle.None;
            _innerTextBox.Dock = DockStyle.None;
            _innerTextBox.BackColor = Color.White;
            _innerTextBox.ForeColor = Color.Black;

            // 焦点和文本变化时，触发内部 TextBox 自己的重绘，从而刷新水印
            _innerTextBox.GotFocus += (s, e) => { _isFocused = true; _innerTextBox.Invalidate(); Invalidate(); };
            _innerTextBox.LostFocus += (s, e) => { _isFocused = false; _innerTextBox.Invalidate(); Invalidate(); };
            _innerTextBox.TextChanged += (s, e) => { _innerTextBox.Invalidate(); Invalidate(); };

            this.Controls.Add(_innerTextBox);

            this.Padding = new Padding(0);
            this.BackColor = Color.White;
            this.DoubleBuffered = true;

            Height = GetPreferredSize(Size).Height;
        }

        private const int SafeMargin = 8;

        private void UpdateInnerBounds()
        {
            if (_innerTextBox == null) return;

            int w = Math.Max(0, ClientSize.Width - (SafeMargin * 2));
            int x = SafeMargin;

            if (Multiline)
            {
                int h = Math.Max(0, ClientSize.Height - (SafeMargin * 2));
                _innerTextBox.SetBounds(x, SafeMargin, w, h);
            }
            else
            {
                int preferredHeight = _innerTextBox.PreferredSize.Height;
                int y = (ClientSize.Height - preferredHeight) / 2;
                _innerTextBox.SetBounds(x, y, w, preferredHeight);
            }
        }

        // 【核心修复 2】：直接在内部 TextBox 的画布上绘制水印，彻底解决图层遮挡问题
        private void DrawWaterMark(Graphics g)
        {
            if (string.IsNullOrEmpty(_innerTextBox.Text) && !_isFocused && !string.IsNullOrEmpty(_waterMarkText))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                using (SolidBrush brush = new SolidBrush(_waterMarkColor))
                {
                    // 微调偏移，让水印文字与 TextBox 内部真实文字的左边缘对齐
                    float x = 1;
                    float y = (_innerTextBox.Height - g.MeasureString(_waterMarkText, this.Font).Height) / 2;

                    g.DrawString(_waterMarkText, this.Font, brush, x, y);
                }
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            UpdateInnerBounds();
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (!Multiline)
            {
                height = GetPreferredSize(new Size(width, height)).Height;
                specified &= ~BoundsSpecified.Height;
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (!Multiline && _innerTextBox != null)
            {
                int h = _innerTextBox.PreferredSize.Height + (SafeMargin * 2);
                return new Size(proposedSize.Width, h);
            }
            return base.GetPreferredSize(proposedSize);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = ClientSize.Width;
            int h = ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            Color bgColor = UseCustomTheme ? this.BackColor : ThemeManager.BackColor;
            Color textColor = UseCustomTheme ? this.ForeColor : ThemeManager.ForeColor;
            Color currentBorderColor = _isFocused
                ? (UseCustomTheme ? _focusBorderColor : ThemeManager.PrimaryColor)
                : (UseCustomTheme ? _borderColor : FormHelp.AdjustBrightness(ThemeManager.PrimaryColor, 0.5f));

            Rectangle outerRect = new Rectangle(0, 0, w - 1, h - 1);
            Rectangle innerRect = new Rectangle(borderWidth, borderWidth, w - borderWidth*3, h - borderWidth * 3);
            int innerRadius = Math.Max(0, _cornerRadius - 1);

            using (GraphicsPath outerPath = RectangleHelp.CreateRoundedRectanglePath(outerRect, _cornerRadius))
            using (GraphicsPath innerPath = RectangleHelp.CreateRoundedRectanglePath(innerRect, innerRadius))
            {
                using (SolidBrush borderBrush = new SolidBrush(currentBorderColor))
                    g.FillPath(borderBrush, outerPath);

                using (SolidBrush bgBrush = new SolidBrush(bgColor))
                    g.FillPath(bgBrush, innerPath);

                using (Pen p = new Pen(currentBorderColor, borderWidth))
                {
                    g.DrawPath(p, outerPath);
                }
            }

            // 同步内部颜色
            _innerTextBox.BackColor = bgColor;
            _innerTextBox.ForeColor = textColor;

            // 【注意】这里删除了原先在此处画水印的代码，因为已经移到 DrawWaterMark 中
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            _innerTextBox.Focus();
        }

        public override void OnThemeChanged()
        {
            base.OnThemeChanged();
            if (!UseCustomTheme)
            {
                _innerTextBox.BackColor = this.BackColor = UseCustomTheme ? this.BackColor : ThemeManager.BackColor;
                _innerTextBox.ForeColor = this.ForeColor = UseCustomTheme ? this.ForeColor : ThemeManager.ForeColor;
                _borderColor = UseCustomTheme ? this.BackColor : ThemeManager.PrimaryColor;
                _innerTextBox.Invalidate(); // 主题切换时通知内部刷新水印颜色
                this.Invalidate();
            }
        }
    }
}