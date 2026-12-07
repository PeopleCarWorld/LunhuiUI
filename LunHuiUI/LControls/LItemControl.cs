using LunHuiUI.LHelps;
using LunHuiUI.LThemes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LunHuiUI.LControls
{
    [DesignerCategory("Code")]
    [DefaultEvent("Click")]
    class LItemControl : LPanel
    {
        public LItemControl()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            lSwitch = new LSwitch();
            lSwitch.Left = this.Width - Padding.Horizontal - lSwitch.Width;
            lSwitch.Top = (this.Height - lSwitch.Height) / 2;
            lSwitch.Visible = showSwitch;
            lSwitch.UseLightBg = true;
            lSwitch.Cursor = Cursors.Hand;
            lSwitch.CheckedChanged += LSwitch_CheckedChanged;
            this.Controls.Add(lSwitch);
            this.CheckedChanged += LItemControl_CheckedChanged;
            if (useLightBg)
            {
                ShowBorder = false;
            }
            else
            {
                ShowBorder = true;
            }
        }

        private void LItemControl_CheckedChanged(object sender, EventArgs e)
        {
            if (lSwitch.Checked != this.Checked) lSwitch.Checked = this.Checked;
        }

        private void LSwitch_CheckedChanged(object sender, EventArgs e)
        {
            if (this.Checked != (sender as LSwitch).Checked) this.Checked = (sender as LSwitch).Checked;
        }

        [Category("Action")]
        [Description("Checked状态发生变化时触发")]
        public event EventHandler CheckedChanged;
        protected virtual void OnCheckedChanged(EventArgs e)
        {
            CheckedChanged?.Invoke(this, e);
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool ShowBorder
        {
            get { return base.ShowBorder; }
            set
            {
                if (useLightBg)
                {
                    base.ShowBorder = false;
                }
                else
                {
                    base.ShowBorder = value;
                }
                Invalidate();
            }
        }

        private bool useLightBg = true;

        [Category("LItemControl外观")]
        [Description("是否使用亮色背景"), DefaultValue(true)]
        public bool UseLightBg
        {
            get { return useLightBg; }
            set
            {
                useLightBg = value;
                if (lSwitch != null)
                {
                    lSwitch.UseLightBg = useLightBg;
                }
                if (useLightBg)
                {
                    base.ShowBorder = false;
                }
                else
                {
                    base.ShowBorder = true;
                }
                Invalidate();
            }
        }

        private readonly LSwitch lSwitch;

        private bool showSwitch = false;
        [Category("LItemControl外观")]
        [Description("开关是否隐藏"), DefaultValue(false)]
        public bool ShowSwitch
        {
            get { return showSwitch; }
            set
            {
                showSwitch = value;
                if (lSwitch != null)
                {
                    lSwitch.Visible = showSwitch;
                }
            }
        }

        private bool showText = true;
        [Category("LItemControl外观")]
        [Description("文字是否显示"), DefaultValue(true)]
        public bool ShowText
        {
            get { return showText; }
            set { showText = value;Invalidate(); }
        }
        private bool _checked = false;
        [Category("LItemControl外观")]
        [Description("开关是否开启"), DefaultValue(false)]
        public bool Checked
        {
            get { return _checked; }
            set
            {
                _checked = value;
                OnCheckedChanged(EventArgs.Empty);
            }
        }

        private Image _image;

        [Category("LItemControl外观")]
        [Description("图标"), DefaultValue(typeof(Image))]
        public Image Image
        {
            get => _image;
            set
            {
                _image = value;
                Invalidate();
            }
        }

        private Color cardColor = FormHelp.AdjustBrightness(ThemeManager.PrimaryColor, 0.97f);

        [Category("LItemControl外观")]
        [Description("卡片颜色"), DefaultValue(typeof(Color))]
        public Color CardColor
        {
            get { return cardColor; }
            set
            {
                cardColor = value;
                Invalidate();
            }
        }
        public override string Text
        {
            get { return base.Text; }
            set
            {
                base.Text = value;
                Invalidate();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            if (lSwitch != null)
            {
                lSwitch.Left = this.Width - Padding.Horizontal - lSwitch.Width;
                lSwitch.Top = (this.Height - lSwitch.Height) / 2;
            }
            base.OnResize(e);
        }
        public override void OnThemeChanged()
        {
            base.OnThemeChanged();
            if (!UseCustomTheme)
            {
                cardColor = FormHelp.AdjustBrightness(ThemeManager.PrimaryColor, 0.97f);
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle cardRect = new Rectangle(Padding.Left - 2, Padding.Top - 2, Width - Padding.Horizontal + 4, Height - Padding.Vertical + 4);
            if (useLightBg)
            {
                Color cColor = UseCustomTheme ? cardColor : FormHelp.AdjustBrightness(ThemeManager.PrimaryColor, 0.97f);
                using (Brush b = new SolidBrush(cColor))
                using (GraphicsPath path = RectangleHelp.CreateRoundedRectanglePath(cardRect, CornerRadius))
                using (Pen p = new Pen(Color.LightGray, 1))
                {
                    g.FillPath(b, path);
                    g.DrawPath(p, path);
                }
            }            

            Rectangle imgRect= new Rectangle(Padding.Left, Padding.Top, Width - Padding.Horizontal, Height - Padding.Vertical);
            Color FColor = UseCustomTheme ? ForeColor : ThemeManager.ForeColor;//字体颜色
            if (_image != null)
            {
                g.DrawImage(_image, imgRect);
            }

            int txtLeft = _image == null ? Padding.Left +10: imgRect.Right + 10;
            if (!string.IsNullOrEmpty(Text) && showText)
            {
                Size sf = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                int txtTop = (Height - sf.Height) / 2;
                
                TextRenderer.DrawText(
                            g,
                            Text,
                            Font,
                            new Point(txtLeft, txtTop),
                            FColor,
                            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                        );

            }
        }
    }
}
