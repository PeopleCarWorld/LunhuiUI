using LunHuiUI.LHelps;
using LunHuiUI.LControlsBase;
using LunHuiUI.LThemes;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LunHuiUI.LControls
{
    /// <summary>
    /// 无法滚动且不带滚动条的LPanel
    /// </summary>
    public partial class LPanel : LContainerControl
    {
        public LPanel()
        {
            //InitializeComponent();
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            this.Padding = new Padding(borderWidth + 4);
            this.AutoScroll = false;
            if (!UseCustomTheme)
            {
                borderColor = ThemeManager.PrimaryColor;
                BackColor = ThemeManager.BackColor;
                ForeColor = ThemeManager.ForeColor;
            }
        }
        public override void OnThemeChanged()
        {
            base.OnThemeChanged();
            if (!UseCustomTheme)
            {
                borderColor = ThemeManager.PrimaryColor;
                BackColor = ThemeManager.BackColor;
                ForeColor = ThemeManager.ForeColor;
                Invalidate();
            }
        }

        #region 私有字段
        private Color borderColor = ThemeManager.PrimaryColor;//边框颜色
        private bool showBorder = true;//是否显示边框
        private int borderWidth = 1;//边框宽度
        private int _cornerRadius = 4;//圆角大小
        #endregion

        #region 属性
        [Category("LPanel外观")]
        [Description("边框宽度")]
        [DefaultValue(1), Browsable(true)]
        public virtual int BorderWidth
        {
            get { return borderWidth; }
            set
            {
                borderWidth = Math.Max(0, value);
                this.Padding = new Padding(borderWidth + 4);
                Invalidate();
            }
        }

        [Category("LPanel外观")]
        [Description("是否显示边框")]
        [DefaultValue(true), Browsable(true)]
        public virtual bool ShowBorder
        {
            get { return showBorder; }
            set
            {
                showBorder = value;
                Invalidate();
            }
        }

        [Category("LPanel外观")]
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

        [Category("LPanel外观")]
        [Description("边框颜色，UseCustomTheme=true才生效")]
        [DefaultValue(typeof(Color),"30, 136, 229"), Browsable(true)]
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

        #region 重写的属性
        public new Color BackColor
        {
            get
            {
                return base.BackColor;
            }
            set
            {
                if (value == Color.Transparent)
                {
                    MessageBox.Show("LPanel背景不能为透明色", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                base.BackColor = value;
                Invalidate();
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool AutoScroll
        {
            get { return base.AutoScroll; }
            set
            {
                base.AutoScroll = false;
            }
        }
        #endregion


        /// <summary>
        /// 计算需要的内部边距：必须大于等于边框预留和圆角半径，防止子控件压边框
        /// </summary>
        private Padding GetDesiredPadding()
        {
            int val = Math.Max(borderWidth + 4, _cornerRadius);
            return new Padding(val);
        }

        /// <summary>
        /// 将base.Padding强制同步为我们计算出来的值
        /// </summary>
        private void SyncInnerPadding()
        {
            var wantPad = GetDesiredPadding();
            if (base.Padding.Equals(wantPad))
                return;

            base.Padding = wantPad;
        }

        /// <summary>
        /// 真正拦截入口：系统/设计器修改base.Padding会触发这个，立刻复原
        /// </summary>
        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            var wantPad = GetDesiredPadding();
            if (!base.Padding.Equals(wantPad))
            {
                SyncInnerPadding();
            }
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            
            if (!showBorder || borderWidth <= 0)
                return;

            Color drawColor = UseCustomTheme ? borderColor : ThemeManager.PrimaryColor;
            if (!Enabled) drawColor = Color.FromArgb(200, 200, 200);

            // Padding每边固定值 borderWidth +4
            int pad = Padding.All;
            // 线条中心线：落在Padding空白区域正中间
            int lineOffset = pad / 2;

            // 【核心修复】：动态获取滚动条尺寸，防止滚动条遮挡边框
            int rightOffset = VScroll ? SystemInformation.VerticalScrollBarWidth : 0;
            int bottomOffset = HScroll ? SystemInformation.HorizontalScrollBarHeight : 0;

            // 路径是边框线条的中线矩形，动态减去滚动条宽度/高度
            Rectangle rect = new Rectangle(
                lineOffset,
                lineOffset,
                Width - pad - rightOffset,
                Height - pad - bottomOffset
            );

            // 防止内容过小导致画图报错
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (var path = RectangleHelp.CreateRoundedRectanglePath(rect, _cornerRadius))
            using (Pen pen = new Pen(drawColor, borderWidth))
            {
                pen.Alignment = PenAlignment.Center;
                g.DrawPath(pen, path);
            }
        }
    }
}