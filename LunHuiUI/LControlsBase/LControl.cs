using System;
using System.ComponentModel;
using System.Windows.Forms;
using LunHuiUI.LDesign;
using LunHuiUI.LThemes;
using LunHuiUI.LInterfaces;
using System.Drawing.Drawing2D;
using System.Drawing;
using LunHuiUI.LEventArgs;
using System.ComponentModel.Design;
using LunHuiUI.LHelps;

namespace LunHuiUI.LControlsBase
{
    /// <summary>
    /// 控件的基类
    /// </summary>
    [Designer(typeof(LControlDesigner))]
    [DesignerCategory("Code")]
    public abstract partial class LControl : Control, LThemeInterface
    {
        private bool useCustomTheme = false;

        [Category("LunhuiUI")]
        [Description("是否使用自定义主题"), DefaultValue(false)]
        public virtual bool UseCustomTheme
        {
            get => useCustomTheme;
            set
            {
                if (useCustomTheme == value) return;
                
                useCustomTheme = value;
                if (useCustomTheme)
                {
                    borderColor = customBorderColor;
                    BackColor = customBackColor;
                    ForeColor = customForeColor;
                    disabledColor = customDisableColor;
                }
                OnThemeChanged();
            }
        }

        [Browsable(true)]
        [Description("获取或设置控件内的空白")]
        [DefaultValue(typeof(Padding), "3,3,3,3")]
        public new virtual Padding Padding
        {
            get => base.Padding;
            set
            {
                base.Padding = value;
                Invalidate();
            }
        }

        [Browsable(true)]
        [DefaultValue(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override bool AutoSize
        {
            get => base.AutoSize;
            set
            {
                base.AutoSize = value;
                ApplyAutoSizing();
                Invalidate();
            }
        }

        /// <summary>
        /// 控件的基类
        /// </summary>
        public LControl()
        {
            // 统一开启双缓冲，子类无需重复写
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.Selectable,
            true);
            this.Padding = new Padding(3, 3, 3, 3);
            if (!useCustomTheme)
            {
                BackColor = LThemeManager.BackColor;
                borderColor = LThemeManager.PrimaryColor;
                ForeColor = LThemeManager.ForeColor;
                disabledColor = LThemeManager.DisabledColor;
            }
            // 订阅全局主题事件
            LThemeManager.Register(this);
        }
        private Color customDisableColor = LThemeManager.DisabledColor;
        /// <summary>
        /// 自定义主题时存储的边框颜色
        /// </summary>
        private Color customBorderColor = LThemeManager.PrimaryColor;
        /// <summary>
        /// 自定义主题时存储的背景颜色
        /// </summary>
        private Color customBackColor = LThemeManager.BackColor;
        /// <summary>
        /// 自定义主题时存储的字体颜色
        /// </summary>
        private Color customForeColor = LThemeManager.ForeColor;


        /// <summary>
        /// 供子类重写的主题变化核心方法
        /// </summary>
        public virtual void OnThemeChanged()
        {
            if (!useCustomTheme)
            {
                BackColor = disabled ? LThemeManager.DisabledColor : LThemeManager.BackColor;
                borderColor = disabled ? LThemeManager.DisabledColor : LThemeManager.PrimaryColor;
                ForeColor = disabled ? LThemeManager.DisabledColor : LThemeManager.DisabledForeColor;
                disabledColor = LThemeManager.DisabledColor;
            }

            if (IsHandleCreated && InvokeRequired)
            {
                Invoke(new Action(() => Invalidate()));
                return;
            }

            if (IsHandleCreated)
            {
                Invalidate();
            }
        }

        public override Color BackColor
        {
            get => base.BackColor;
            set
            {
                if (useCustomTheme)
                {
                    customBackColor = value;
                }
                base.BackColor = value;
            }
        }

        public override Color ForeColor
        {
            get => base.ForeColor;
            set
            {
                if (useCustomTheme)
                {
                    customForeColor = value;
                }
                base.ForeColor = value;
            }
        }


        private Color disabledColor = Color.Gray;// 控件禁用时的颜色

        /// <summary>
        /// 控件禁用时的颜色
        /// </summary>
        [Category("LControl外观")]
        [Description("控件禁用时的颜色"), DefaultValue(typeof(Color), "Gray")]
        public Color DisabledColor
        {
            get => disabledColor;
            set
            {
                disabledColor = value;
                if (useCustomTheme)
                {
                    customDisableColor = value;
                }
                Invalidate();
            }
        }
        // 定义边框和圆角属性
        private Color borderColor = LThemeManager.PrimaryColor;
        private int borderWidth = 1;
        private bool showBorder = true;
        private int cornerRadius = 4;

        /// <summary>
        /// 边框颜色
        /// </summary>
        [Category("LControl外观")]
        [Description("边框颜色")]
        [DefaultValue(typeof(Color),"30,136,229")]
        public virtual Color BorderColor
        {
            get => borderColor;
            set
            {
                borderColor = value;
                if (useCustomTheme)
                {
                    customBorderColor = value;
                }
                Invalidate();
            }
        }
        /// <summary>
        /// 边框宽度
        /// </summary>
        [Category("LControl外观")]
        [Description("边框宽度")]
        [DefaultValue(1)]
        public virtual int BorderWidth
        {
            get => borderWidth;
            set { borderWidth = Math.Max(1, value); Invalidate(); }
        }
        /// <summary>
        /// 是否显示边框
        /// </summary>
        [Category("LControl外观")]
        [Description("是否显示边框")]
        [DefaultValue(true)]
        public virtual bool ShowBorder
        {
            get => showBorder;
            set { showBorder = value; Invalidate(); }
        }
        /// <summary>
        /// 圆角半径
        /// </summary>
        [Category("LControl外观")]
        [Description("圆角半径")]
        [DefaultValue(4)]
        public virtual int CornerRadius
        {
            get => cornerRadius;
            set { cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        private bool disabled = false;
        /// <summary>
        /// 是否禁用控件
        /// </summary>
        [Category("LControl外观")]
        [Description("是否禁用控件")]
        [DefaultValue(false)]
        public bool Disabled
        {
            get => disabled;
            set
            {
                if (disabled == value) return; 
                disabled = value;
                if (!DesignMode)
                {
                    base.Enabled = !value;
                }
                Invalidate();
            }
        }
        /// <summary>
        /// 获取或设置一个值，该值指示控件是否可以对用户交互作出响应。
        /// </summary>
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool Enabled
        {
            get => base.Enabled;
            set => base.Enabled = value;
        }

        /// <summary>
        /// 绘制带圆角的背景和边框
        /// </summary>
        protected virtual void DrawBorder(Graphics g, Rectangle rect)
        {
            // 获取颜色
            Color bColor = Disabled?disabledColor: UseCustomTheme ? BorderColor : LThemeManager.PrimaryColor;

            // 绘制边框
            if (ShowBorder && borderWidth > 0)
            {
                Rectangle borderRect = new Rectangle(rect.X, rect.Y, rect.Width - borderWidth, rect.Height - borderWidth);
                using (GraphicsPath borderPath = RectangleHelp.CreateRoundedRectanglePath(borderRect, CornerRadius))
                using (Pen p = new Pen(bColor, borderWidth))
                {
                    g.DrawPath(p, borderPath);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 注意：这里取消订阅的方法名要和上面订阅的一致
                LThemeManager.Unregister(this);
            }
            base.Dispose(disposing);
        }

        #region AutoSize逻辑
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (!DesignMode && AutoSize)
            {
                base.SetBoundsCore(x, y, PreferredSize.Width, PreferredSize.Height, specified & BoundsSpecified.Location);
            }
            else
            {
                base.SetBoundsCore(x, y, width, height, specified);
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
        protected virtual void ApplyAutoSizing()
        {
            if (!AutoSize) return;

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
    }
}