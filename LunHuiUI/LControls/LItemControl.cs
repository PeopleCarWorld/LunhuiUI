using LunHuiUI.LEventArgs;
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
    public class LItemControl : LPanel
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
            lSwitch.CornerRadius = lSwitch.Height;
            lSwitch.CheckedChanged += LSwitch_CheckedChanged;
            this.Controls.Add(lSwitch);
            this.CheckedChanged += LItemControl_CheckedChanged;
            if (!useLightBackColor)
            {
                ShowBorder = false;
            }
            else
            {
                ShowBorder = true;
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
        private Bitmap _shadowCache;

        private int shadowMargin = 5;
        /// <summary>
        /// 为控件阴影所留的边距大小
        /// </summary>
        [Browsable(true)]
        [Category("LItemControl外观")]
        [Description("为控件阴影所留的边距大小")]
        [DefaultValue(5)]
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
        [Browsable(true)]
        [Description("是否显示边框，当useLightBg为false时不会显示")]
        public override bool ShowBorder
        {
            get { return base.ShowBorder; }
            set
            {
                base.ShowBorder = value;
                Invalidate();
            }
        }

        private bool showShadow = true;

        [Category("LItemControl外观")]
        [Description("是否显示阴影"), DefaultValue(true)]
        public bool ShowShadow
        {
            get => showShadow;
            set
            {
                showShadow = value;
                Invalidate();
            }
        }

        private bool useLightBackColor = true;

        [Category("LItemControl外观")]
        [Description("是否使用亮色背景"), DefaultValue(true)]
        public bool UseLightBackColor
        {
            get { return useLightBackColor; }
            set
            {
                useLightBackColor = value;
                if (lSwitch != null)
                {
                    lSwitch.UseLightBg = useLightBackColor;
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

        private Color cardColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.97f);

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
            RebuildShadowCache();
            base.OnResize(e);
        }
        public override void OnThemeChanged()
        {
            base.OnThemeChanged();
            if (!UseCustomTheme)
            {
                cardColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.97f);
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle cardRect = new Rectangle(shadowMargin, shadowMargin, Width - shadowMargin*2, Height - shadowMargin*2);
            Color bdColor = UseCustomTheme ? BorderColor : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.5f);
            if (useLightBackColor)
            {
                // 绘制阴影
                if (ShowShadow && ShadowMargin > 0 && _shadowCache != null)
                {
                    g.DrawImage(_shadowCache, 0, 0);
                }
                Color cColor = UseCustomTheme ? cardColor : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.97f);
                using (Brush b = new SolidBrush(cColor))
                using (GraphicsPath path = RectangleHelp.CreateRoundedRectanglePath(cardRect, CornerRadius))
                using (Pen p = new Pen(bdColor, 1))
                {
                    g.FillPath(b, path);
                    if(ShowBorder) g.DrawPath(p, path);
                }
            }            

            Rectangle imgRect= new Rectangle(Padding.Left, Padding.Top, Width - Padding.Horizontal, Height - Padding.Vertical);
            Color FColor = UseCustomTheme ? ForeColor : LThemeManager.ForeColor;//字体颜色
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
