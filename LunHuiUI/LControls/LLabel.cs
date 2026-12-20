using LunHuiUI.LEventArgs;
using LunHuiUI.LControlsBase;
using LunHuiUI.LThemes;
using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LInterfaces;
using LunHuiUI.LHelps;

namespace LunHuiUI.LControls
{
    [DesignerCategory("Code")]
    public class LLabel : Label,LThemeInterface
    {
        private bool showBorder = true;
        private Color borderColor = LThemeManager.PrimaryColor;
        private int cornerRadius = 4;

        public LLabel()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            if (!useCustomTheme)
            {
                BackColor = LThemeManager.BackColor;
                ForeColor = LThemeManager.ForeColor;
            }
            LThemeManager.Register(this);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                LThemeManager.Unregister(this);
            }
            base.Dispose(disposing);
        }
        #region 属性
        private bool useCustomTheme = false; // 默认不使用自定义主题
        [Category("LLabel外观")]
        [Description("是否启用自定义主题颜色。关闭时跟随全局主题，开启后才允许单独设置 TitleColor")]
        [DefaultValue(false), Browsable(true)]
        public bool UseCustomTheme
        {
            get { return useCustomTheme; }
            set
            {
                useCustomTheme = value;

                // 如果重新关闭了自定义主题，立刻恢复成当前的全局主题色
                if (!useCustomTheme)
                {
                    BackColor = LThemeManager.BackColor;
                }

                Invalidate();
            }
        }

        [Category("LLabel外观")]
        [Description("控件最大尺寸，配合 AutoSizing 可实现自动换行")]
        public override Size MaximumSize
        {
            get => base.MaximumSize;
            set
            {
                base.MaximumSize = value;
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
            get => cornerRadius;
            set
            {
                cornerRadius = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("LLabel外观")]
        [Description("边框颜色，_useCustomTheme=true才生效")]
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
        #region 隐藏的属性

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FlatStyle FlatStyle
        {
            get => base.FlatStyle;
            set => base.FlatStyle = FlatStyle.Standard;
        }
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new BorderStyle BorderStyle
        {
            get => base.BorderStyle;
            set => base.BorderStyle = BorderStyle.None;
        }
        #endregion
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Color bdColor = useCustomTheme ? borderColor : LThemeManager.PrimaryColor;
            //g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (showBorder)
            {

                Rectangle rect = new Rectangle(0, 0, Width - borderWidth, Height - borderWidth);
                using (Pen p = new Pen(bdColor, borderWidth))
                using (GraphicsPath path = RectangleHelp.CreateRoundedRectanglePath(rect, cornerRadius))
                {
                    g.DrawPath(p, path);
                }
            }
        }

        public void OnThemeChanged()
        {
            if (!useCustomTheme)
            {
                BackColor = LThemeManager.BackColor;
                ForeColor = LThemeManager.ForeColor;
            }
        }
    }
}