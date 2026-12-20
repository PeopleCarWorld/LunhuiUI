using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LEventArgs;
using LunHuiUI.LThemes;
using LunHuiUI.LHelps;

namespace LunHuiUI.LControls
{
    [DesignerCategory("Code")]
    public class LSlider : LPanel
    {
        private int _value = 50;
        private int _maximum = 100;
        private int _minimum = 0;
        private Color _fillColor = LThemeManager.PrimaryColor;

        public LSlider()
        {
            // 把 LPanel 的 Padding 改小，刚好留出边框的厚度即可，这样滑块填充区就能完美贴合边框内侧
            // 假设默认边框是 1px
            this.Padding = new Padding(1);
            this.AutoScroll = false;
            Cursor = Cursors.Hand;
            Height = 30;
        }

        #region 属性 & 事件
        [Browsable(true)]
        public override bool ShowBorder { get => base.ShowBorder; set => base.ShowBorder = value; }

        private float _minimumFloat = 0.0f;
        private float _maximumFloat = 1.0f;

        [Category("LSlider外观")]
        [Description("浮点数最小值")]
        [DefaultValue(0.0f)]
        public float MinimumFloat
        {
            get => _minimumFloat;
            set
            {
                _minimumFloat = value;
                // 确保最大值比最小值大
                if (_maximumFloat <= _minimumFloat) _maximumFloat = _minimumFloat + 0.1f;
                Invalidate();
            }
        }

        [Category("LSlider外观")]
        [Description("浮点数最大值")]
        [DefaultValue(1.0f)]
        public float MaximumFloat
        {
            get => _maximumFloat;
            set
            {
                _maximumFloat = value;
                // 确保最大值比最小值大
                if (_maximumFloat <= _minimumFloat) _minimumFloat = _maximumFloat - 0.1f;
                Invalidate();
            }
        }

        [Category("LSlider外观")]
        [Description("获取或设置当前的浮点数值")]
        [Browsable(false)]
        public float FloatValue
        {
            get
            {
                // 1. 算出当前的比例 (0.0 ~ 1.0)
                float ratio = (float)(_value - _minimum) / (_maximum - _minimum);
                // 2. 映射到你的浮点区间 (比如 0.4 ~ 0.6)
                return _minimumFloat + (ratio * (_maximumFloat - _minimumFloat));
            }
            set
            {
                // 1. 限制传入值在允许的浮点区间内
                float safeValue = Math.Max(_minimumFloat, Math.Min(_maximumFloat, value));
                // 2. 将浮点值反算回整数比例 (0.0 ~ 1.0)
                float ratio = (safeValue - _minimumFloat) / (_maximumFloat - _minimumFloat);
                // 3. 映射为内部的整数值
                Value = _minimum + (int)Math.Round(ratio * (_maximum - _minimum));
            }
        }


        [Category("LSlider外观"), DefaultValue(50)]
        public int Value
        {
            get => _value;
            set
            {
                int newValue = Math.Max(_minimum, Math.Min(_maximum, value));
                if (_value == newValue) return;
                _value = newValue;
                OnValueChanged(EventArgs.Empty);
                Invalidate();
            }
        }

        [Category("LSlider外观"), DefaultValue(100)]
        public int Maximum
        {
            get => _maximum;
            set { _maximum = Math.Max(1, value); if (_value > _maximum) _value = _maximum; Invalidate(); }
        }

        [Category("LSlider外观"), DefaultValue(0)]
        public int Minimum
        {
            get => _minimum;
            set { _minimum = Math.Max(0, value); if (_value < _minimum) _value = _minimum; Invalidate(); }
        }

        [Category("LSlider外观")]
        public Color FillColor
        {
            get => _fillColor;
            set { if (UseCustomTheme) { _fillColor = value; Invalidate(); } }
        }

        public event EventHandler ValueChanged;
        protected virtual void OnValueChanged(EventArgs e) => ValueChanged?.Invoke(this, e);
        #endregion

        #region 交互逻辑
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) UpdateValueByMouse(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button == MouseButtons.Left) UpdateValueByMouse(e.X);
        }

        private void UpdateValueByMouse(int mouseX)
        {
            if (Width <= 0) return;
            mouseX = Math.Max(0, Math.Min(Width, mouseX));
            double ratio = (double)mouseX / Width;
            Value = _minimum + (int)Math.Round(ratio * (_maximum - _minimum));
        }

        public override void OnThemeChanged()
        {
            base.OnThemeChanged();
            if (!UseCustomTheme)
            {
                _fillColor = LThemeManager.PrimaryColor;
            }
        }
        #endregion

        #region 绘制逻辑
        protected override void OnPaint(PaintEventArgs e)
        {
            // 1. 完美调用基类，让 LPanel 把你画好的底、边框、圆角全都画出来
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (ShowBorder) base.DrawBorder(g, ClientRectangle);
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int offset = this.BorderWidth;
            int x = Math.Max(0, Padding.Left - offset);
            int y = Math.Max(0, Padding.Top - offset);
            int w = Width - Padding.Horizontal + (offset * 2);
            int h = Height - Padding.Vertical + (offset * 2);

            Rectangle innerRect = new Rectangle(x, y, w, h);


            if (innerRect.Width <= 0 || innerRect.Height <= 0) return;

            // 3. 计算进度并绘制
            Color drawFill = UseCustomTheme ? _fillColor : LThemeManager.PrimaryColor;
            float progressRatio = (float)(_value - _minimum) / (_maximum - _minimum);
            int progressWidth = (int)Math.Round(innerRect.Width * progressRatio);

            if (progressWidth > 0)
            {
                var oldState = g.Save();

                // 裁剪法：只保留左侧，右侧直接切断
                g.SetClip(new Rectangle(innerRect.X, innerRect.Y, progressWidth, innerRect.Height));

                // 内部圆角必须比外部边框圆角略小，才能完美贴合
                int innerRadius = Math.Max(0, this.CornerRadius - BorderWidth);

                using (var fillPath = RectangleHelp.CreateRoundedRectanglePath(innerRect, innerRadius))
                using (var fillBrush = new SolidBrush(drawFill))
                {
                    g.FillPath(fillBrush, fillPath);
                }
                g.Restore(oldState);
            }
        }
        #endregion
    }
}