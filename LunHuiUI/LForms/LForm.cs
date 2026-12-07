using LunHuiUI.LHelps;
using LunHuiUI.LControls;
using LunHuiUI.LThemes;
using LunHuiUI.LInterfaces;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LunHuiUI.LForms
{
    public partial class LForm : Form, LThemeInterface
    {
        public LForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;//设置本窗体
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true); // 禁止擦除背景.
            SetStyle(ControlStyles.DoubleBuffer, true); // 双缓冲

            this.Padding = new Padding(3, 30, 3, 3);
            //ApplyShadows(this);
            this.MaximumSize = Screen.PrimaryScreen.WorkingArea.Size;//使窗体最大化时不遮住任务栏

            CloseRect = new Rectangle(Width - Padding.Top, 0, Padding.Top - 1, Padding.Top - 1);
            MaxRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top - 1, Padding.Top - 1);
            if (showMaxBt == false)
            {
                MiniRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top - 1, Padding.Top - 1);
                MoreBtRect = showMiniBt ?
                    new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
            }
            else
            {
                MiniRect = new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                MoreBtRect = showMiniBt ?
                    new Rectangle(Width - Padding.Top * 4, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
            }
            IconRect = new Rectangle(new Point(4, 4), new Size(this.Padding.Top - 8, this.Padding.Top - 8));
            TitleRect = new Rectangle(0, 0, Width, titleHeight);

            // 订阅全局主题改变事件
            //ThemeManager.ThemeChanged += OnGlobalThemeChanged;
            ThemeManager.Register(this);
            // 初始化颜色（如果初始化时没从设计器取值）
            if (!_useCustomTheme)
            {
                themeColor = ThemeManager.PrimaryColor;
                BackColor = ThemeManager.BackColor;
            }

            _lastWindowState = WindowState;
            this.CloseButtonClick += LForm_CloseButtonClick;
            this.MaxButtonClick += LForm_MaxButtonClick;
            this.MiniButtonClick += LForm_MiniButtonClick;
            //设置窗体阴影
            DwmShadowNative.ApplyDwmShadow(this, showShadow);
        }


        private void LForm_CloseButtonClick(object sender, MouseEventArgs e)
        {
            this.Close();
        }
        private Rectangle _restoreBounds;

        private void LForm_MaxButtonClick(object sender, MouseEventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                _restoreBounds = this.Bounds;
                this.WindowState = FormWindowState.Maximized;
            }
            else if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal; 
                this.Bounds = _restoreBounds;
            }
            
        }

        private void LForm_MiniButtonClick(object sender, MouseEventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        #region 自定义属性

        /// <summary>
        /// 是否允许拖拽窗体边缘改变大小
        /// </summary>
        [Category("LForm外观")]
        [Description("是否允许拖拽窗体边缘改变大小"), DefaultValue(true), Browsable(true)]
        public bool AllowResize
        {
            get { return allowResize; }
            set { allowResize = value; }
        }

        [Category("LForm外观")]
        [Description("是否启用自定义主题颜色。关闭时跟随全局主题，开启后才允许单独设置 TitleColor")]
        [DefaultValue(false), Browsable(true)]
        public bool UseCustomTheme
        {
            get { return _useCustomTheme; }
            set
            {
                _useCustomTheme = value;

                // 如果重新关闭了自定义主题，立刻恢复成当前的全局主题色
                if (!_useCustomTheme)
                {
                    themeColor = ThemeManager.PrimaryColor;
                    BackColor = ThemeManager.BackColor;
                }

                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("窗体退出时该字段不为空即可弹窗提示"), DefaultValue(""), Browsable(true)]
        public string ExitString { get; set; }

        [Category("LForm外观")]
        [Description("是否显示标题栏更多按钮"), DefaultValue(false), Browsable(true)]
        public bool ShowMoreBt
        {
            get
            {
                return showMoreBt;
            }
            set
            {
                showMoreBt = value;
                CloseRect = new Rectangle(Width - Padding.Top, 0, Padding.Top, Padding.Top - 1);
                MaxRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                if (showMaxBt == false)
                {
                    MiniRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                    MoreBtRect = showMiniBt ?
                        new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                }
                else
                {
                    MiniRect = new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                    MoreBtRect = showMiniBt ?
                        new Rectangle(Width - Padding.Top * 4, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                }
                IconRect = new Rectangle(new Point(4, 4), new Size(this.Padding.Top - 8, this.Padding.Top - 8)); 
                TitleRect = new Rectangle(0, 0, Width, titleHeight);
                Invalidate(TitleRect);
            }
        }

        /// <summary>
        /// 标题栏高度
        /// </summary>
        [Category("LForm外观")]
        [Description("标题栏高度"), DefaultValue(30), Browsable(true)]
        public int TitleHeight { get { return titleHeight; } set { titleHeight = value; Padding = new Padding(borderWidth, titleHeight, borderWidth, borderWidth); Invalidate(); } }
        /// <summary>
        /// 标题栏颜色
        /// </summary>
        [Category("LForm外观")]
        [Description("主题颜色")]
        [DefaultValue(typeof(Color), "30,136,229"), Browsable(true)]
        public Color ThemeColor
        {
            get { return themeColor; }
            set
            {
                themeColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 窗体标题栏文字及控制按钮颜色
        /// </summary>
        [Category("LForm外观")]
        [Description("窗体标题栏文字及控制按钮颜色"), DefaultValue(typeof(Color), "255,255,255"), Browsable(true)]
        public Color TitleForeColor
        {
            get { return titleForeColor; }
            set
            {
                titleForeColor = value;
                Invalidate(TitleRect);
            }
        }

        /// <summary>
        /// 边框大小
        /// </summary>
        [Category("LForm外观")]
        [Description("边框大小"), DefaultValue(3), Browsable(true)]
        public int BorderWidth { get { return borderWidth; } set { borderWidth = value; Padding = new Padding(borderWidth, titleHeight, borderWidth, borderWidth); Invalidate(); } }
        
        /// <summary>
        /// 是否显示标题栏最大化按钮
        /// </summary>
        [Category("LForm外观")]
        [Description("是否显示标题栏最大化按钮"), DefaultValue(true), Browsable(true)]
        public bool ShowMaxBt
        {
            get
            {
                return showMaxBt;
            }
            set
            {
                showMaxBt = value;
                CloseRect = new Rectangle(Width - Padding.Top, 0, Padding.Top, Padding.Top - 1);
                MaxRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                if (showMaxBt == false)
                {
                    MiniRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                    MoreBtRect = showMiniBt ?
                        new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1) :
                        new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                }
                else
                {
                    MiniRect = new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                    MoreBtRect = showMiniBt ?
                        new Rectangle(Width - Padding.Top * 4, 0, Padding.Top, Padding.Top - 1) :
                        new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                }
                IconRect = new Rectangle(new Point(4, 4), new Size(this.Padding.Top - 8, this.Padding.Top - 8));
                TitleRect = new Rectangle(0, 0, Width, titleHeight);
                Invalidate(TitleRect);
            }
        }

        /// <summary>
        /// 是否显示标题栏最小化按钮
        /// </summary>
        [Category("LForm外观")]
        [Description("是否显示标题栏最小化按钮"), DefaultValue(true), Browsable(true)]
        public bool ShowMiniBt
        {
            get
            {
                return showMiniBt;
            }
            set
            {
                showMiniBt = value;
                CloseRect = new Rectangle(Width - Padding.Top, 0, Padding.Top, Padding.Top - 1);
                MaxRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                if (showMaxBt == false)
                {
                    MiniRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                    MoreBtRect = showMiniBt ?
                        new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1) :
                        new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                }
                else
                {
                    MiniRect = new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                    MoreBtRect = showMiniBt ?
                        new Rectangle(Width - Padding.Top * 4, 0, Padding.Top, Padding.Top - 1) :
                        new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                }
                IconRect = new Rectangle(new Point(4, 4), new Size(this.Padding.Top - 8, this.Padding.Top - 8));
                TitleRect = new Rectangle(0, 0, Width, titleHeight);
                Invalidate(TitleRect);
            }
        }

        /// <summary>
        /// 是否显示窗体边框
        /// </summary>
        [Category("LForm外观")]
        [Description("是否显示窗体边框"), DefaultValue(true), Browsable(true)]
        public bool ShowBorder
        {
            get
            {
                return showBorder;
            }
            set
            {
                showBorder = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 是否使用渐变色
        /// </summary>
        [Category("LForm外观")]
        [Description("是否使用渐变色"), DefaultValue(false), Browsable(true)]
        public bool IsGradient
        {
            get
            {
                return isGradient;
            }
            set
            {
                isGradient = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 是否显示窗体标题文字
        /// </summary>
        [Category("LForm外观")]
        [Description("是否显示窗体标题文字"), DefaultValue(true), Browsable(true)]
        public bool ShowTitle
        {
            get { return showTitle; }
            set { showTitle = value; Invalidate(TitleRect); }
        }

        /// <summary>
        /// 是否显示窗体阴影
        /// </summary>
        [Category("LForm外观")]
        [Description("是否显示窗体阴影"), DefaultValue(true), Browsable(true)]
        public bool ShowShadow
        {
            get
            {
                return showShadow;
            }
            set
            {
                if (showShadow == value)
                {
                    return;
                }
                showShadow = value;
                DwmShadowNative.ApplyDwmShadow(this,showShadow);

                Invalidate();
            }
        }

        /// <summary>
        /// 窗体标题位置
        /// </summary>
        [Category("LForm外观")]
        [Description("窗体标题位置（true为居左，false居中）"), DefaultValue(true), Browsable(true)]
        public bool LeftTitle
        {
            get
            {
                return leftTitle;
            }
            set
            {
                leftTitle = value;
                Invalidate(TitleRect);
            }
        }

        /// <summary>
        /// 渐变强度。0 表示无渐变（纯色），0.4 表示强渐变（通常不要超过 0.5，否则颜色会断层）
        /// </summary>
        [Category("LForm外观")]
        [Description("渐变强度"), DefaultValue(0.4), Browsable(true)]
        public float Intensity
        {
            get => intensity;
            set
            {
                // 限制在 0.4 ~ 0.8 之间，防止用户拉满时颜色刺眼
                intensity = Math.Max(0.4f, Math.Min(0.8f, value));

                // 因为渐变只影响标题栏，所以只重绘标题栏区域
                if (IsHandleCreated)
                {
                    Invalidate(TitleRect);
                }
            }
        }
        // <summary>
        /// 窗体打开/关闭时的动画速度
        /// </summary>
        [Category("LForm外观")]
        [Description("窗体打开/关闭时的动画速度,改成100即可关闭动画"), DefaultValue(300), Browsable(true)]
        public int AnimMs
        {
            get
            {
                return animMs;
            }
            set
            {
                if (value < 100)
                {
                    animMs = 100;
                    return;
                }
                if (value> 1000)
                {
                    animMs = 1000;
                    return;
                }
                animMs = value;
            }
        }
        #endregion
        #region 私有的字段或属性
        private bool allowResize = true; // 是否允许拖拽改变大小
        private bool _useCustomTheme = false; // 默认不使用自定义主题
        private int animMs = 300;
        private float intensity = 0.5f; // 默认渐变强度
        private bool showMoreBt = true;
        private bool showMiniBt = true;
        private bool showMaxBt = true;
        private bool showBorder = true;
        private bool isGradient = false;
        private bool showTitle = true;
        private bool showShadow = true;
        private bool leftTitle = true;
        private FormWindowState _lastWindowState;
        /// <summary>
        /// 关闭按钮鼠标悬浮背景色区域
        /// </summary>
        private Rectangle CloseRect;

        /// <summary>
        /// 最大化按钮鼠标悬浮背景色区域
        /// </summary>
        private Rectangle MaxRect;

        /// <summary>
        /// 最小化按钮鼠标悬浮背景色区域
        /// </summary>
        private Rectangle MiniRect;
        /// <summary>
        /// 更多按钮鼠标悬浮背景色区域
        /// </summary>
        private Rectangle MoreBtRect;
        /// <summary>
        /// 图标所在位置
        /// </summary>
        private Rectangle IconRect;

        private Rectangle TitleRect;

        private int titleHeight = 30;//标题栏高度
        private Color titleForeColor = Color.White;//标题栏字体以及控制按钮颜色
        private Color themeColor = ThemeManager.PrimaryColor;//标题栏背景色
        private int borderWidth = 3;//边框宽度

        private Timer _fadeInTimer;
        private DateTime _fadeStart;
        #endregion
        #region 隐藏或重写的属性及事件

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool MaximizeBox { get  { return base.MaximizeBox; }set { base.MaximizeBox = true; } }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool MinimizeBox { get { return base.MinimizeBox; } set { base.MinimizeBox = true; } }

        public new FormWindowState WindowState
        {
            get => base.WindowState;
            set
            {
                if (base.WindowState == value)
                    return;
                base.WindowState = value;
                CheckWindowStateChange();
            }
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


        [Category("外观")]
        [Description("是否显示标题栏对窗体的控制按钮"), DefaultValue(false), Browsable(true)]
        public new bool ControlBox
        {
            get
            {
                return base.ControlBox;
            }
            set
            {
                base.ControlBox = value;
                Invalidate(TitleRect);
            }
        }

        /// <summary>
        /// 是否显示标题对窗体的图标
        /// </summary>
        [Category("LForm外观")]
        [Description("是否显示标题栏对窗体的图标"), DefaultValue(true), Browsable(true)]
        public new bool ShowIcon
        {
            get
            {
                return base.ShowIcon;
            }
            set
            {
                base.ShowIcon = value;
                Invalidate(TitleRect);
            }
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new Point Location { get { return base.Location; } }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new Size MaximumSize {  get { return base.MaximumSize; } set { base.MaximumSize = Screen.PrimaryScreen.WorkingArea.Size; } }


        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            // 强制覆盖，LForm的Padding永远固定为：左=borderWidth，上=titleHeight，右=borderWidth，下=borderWidth
            var correctPad = new Padding(borderWidth, titleHeight, borderWidth, borderWidth);
            if (base.Padding != correctPad)
            {
                base.Padding = correctPad;
                return;
            }
            // padding已经正确，更新UI按钮矩形
            CloseRect = new Rectangle(Width - Padding.Top, 0, Padding.Top, Padding.Top - 1);
            MaxRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
            if (showMaxBt == false)
            {
                MiniRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                MoreBtRect = showMiniBt ?
                    new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
            }
            else
            {
                MiniRect = new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                MoreBtRect = showMiniBt ?
                    new Rectangle(Width - Padding.Top * 4, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
            }
            IconRect = new Rectangle(new Point(4, 4), new Size(this.Padding.Top - 8, this.Padding.Top - 8));
            TitleRect = new Rectangle(0, 0, Width, titleHeight);
            Invalidate(TitleRect);
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FormBorderStyle FormBorderStyle
        {
            get
            {
                return base.FormBorderStyle;
            }
            set
            {
                base.FormBorderStyle = FormBorderStyle.None;
            }
        }


        #endregion
        #region 重写的方法

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (animMs > 100 && IsHandleCreated)
            {
                Opacity = 0;
                _fadeStart = DateTime.Now;

                _fadeInTimer = new Timer { Interval = 15 };
                _fadeInTimer.Tick += (s, args) =>
                {
                    var elapsed = (DateTime.Now - _fadeStart).TotalMilliseconds;
                    if (elapsed >= animMs)
                    {
                        Opacity = 1;
                        _fadeInTimer.Stop();
                        _fadeInTimer.Dispose();
                        _fadeInTimer = null;
                        return;
                    }
                    Opacity = (float)(elapsed / animMs);
                };
                _fadeInTimer.Start();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            #region 绘制背景
            Rectangle bgrect = new Rectangle(0, 0, Width, Height);
            Graphics g = e.Graphics;
            Color bgColor = _useCustomTheme ? BackColor : ThemeManager.BackColor;
            g.FillRectangle(new SolidBrush(bgColor), bgrect);
            #endregion
            #region 绘制标题背景
            Color FColor = _useCustomTheme ? themeColor : ThemeManager.PrimaryColor; //颜色1
            Color TColor = FormHelp.GetAutoGradientColor(FColor,intensity);//颜色2
            Brush b;
            if (isGradient)
            {
                b = new LinearGradientBrush(TitleRect, FColor, TColor, LinearGradientMode.Horizontal);
            }
            else
            {
                b = new SolidBrush(FColor);
            }
            g.FillRectangle(b, TitleRect);  //进行上色
            #endregion
            #region 绘制边框
            if (showBorder)
            {
                Rectangle rect = new Rectangle(0, titleHeight, borderWidth, Height - titleHeight);
                g.FillRectangle(b, rect);
                rect = new Rectangle(Width - borderWidth, titleHeight, borderWidth, Height - titleHeight);
                g.FillRectangle(b, rect);
                rect = new Rectangle(0, Height - borderWidth, Width, borderWidth);
                g.FillRectangle(b, rect);

            }
            #endregion
            Pen p;
            #region 绘制控制栏按钮
            Color titleforecolor = _useCustomTheme ? titleForeColor : ThemeManager.TitleForeColor;
            p = new Pen(titleforecolor, 1);
            Color fill = FColor.R * 0.299 + FColor.G * 0.578 + FColor.B * 0.114 >= 129 ? Color.FromArgb(30, Color.FromArgb(60,60,60)) : Color.FromArgb(75, Color.White);//判断是深色背景还是浅色背景来给设置填充色
            if (ControlBox == true)
            {
                Brush closeHoverBrush = new SolidBrush(Color.FromArgb(232, 17, 35));
                #region 绘制关闭按钮
                Point CloseLeftP1 = new Point(this.Width - this.Padding.Top + 10, 9);//左向右斜线第一个点
                Point CloseLeftP2 = new Point(this.Width - 10, this.Padding.Top - 11);//左向右斜线第二个点

                Point CloseRightP1 = new Point(this.Width - 10, 9);//右向左斜线第一个点
                Point CloseRightP2 = new Point(this.Width - this.Padding.Top + 10, this.Padding.Top - 11);//右向左斜线第二个点
                if (isOnCloseBt && !isClose) g.FillRectangle(closeHoverBrush, CloseRect);//鼠标悬浮时绘制关闭按钮背景
                if (!isClose)
                {
                    g.DrawLine(p, CloseLeftP1, CloseLeftP2);
                    g.DrawLine(p, CloseRightP1, CloseRightP2);
                }
                //else
                //{
                //    g.FillRectangle(new SolidBrush(Color.FromArgb(155, Color.FromArgb(128, Color.Gray))), CloseRect);//关闭按钮不可用时的颜色
                //}
                #endregion

                Brush hoverBrush = new SolidBrush(fill);

                #region  绘制最大化按钮
                if (showMaxBt)
                {
                    Point MaxHorizontal1 = new Point(MaxRect.Left + 10, 10);//第一横第一个点，也是第一个竖线第一个点
                    Point MaxHorizontal2 = new Point(MaxRect.Right - 10, 10);//第一横第二个点，也是第二个竖线第一个点

                    Point MaxHorizontal3 = new Point(MaxRect.Left + 10, titleHeight - 10);//第二横第一个点，也是第一个竖线第二个点
                    Point MaxHorizontal4 = new Point(MaxRect.Right - 10, titleHeight - 10);//第二横第二个点，也是第二个竖线第二个点



                    Point MaxHorizontal5 = new Point(MaxRect.Left + 12, 10);
                    Point MaxHorizontal6 = new Point(MaxRect.Right - 10, 10);
                    Point MaxHorizontal7 = new Point(MaxRect.Right - 10, this.Padding.Top - 12);


                    Point MaxHorizontal8 = new Point(MaxRect.Left + 10, 12);//第一横第一个点，也是第一个竖线第一个点
                    Point MaxHorizontal9 = new Point(MaxRect.Right - 12, 12);//第一横第二个点，也是第二个竖线第一个点

                    Point MaxHorizontal10 = new Point(MaxRect.Left + 10, titleHeight - 10);//第二横第一个点，也是第一个竖线第二个点
                    Point MaxHorizontal11 = new Point(MaxRect.Right - 12, titleHeight - 10);//第二横第二个点，也是第二个竖线第二个点

                    if (isOnMaxBt) g.FillRectangle(hoverBrush, MaxRect);//鼠标悬浮时绘制最大化按钮背景
                    if (WindowState == FormWindowState.Normal)
                    {
                        g.DrawLine(p, MaxHorizontal1, MaxHorizontal2);
                        g.DrawLine(p, MaxHorizontal1, MaxHorizontal3);
                        g.DrawLine(p, MaxHorizontal3, MaxHorizontal4);
                        g.DrawLine(p, MaxHorizontal2, MaxHorizontal4);
                    }
                    else if(WindowState == FormWindowState.Maximized)
                    {
                        g.DrawLine(p, MaxHorizontal5, MaxHorizontal6);
                        g.DrawLine(p, MaxHorizontal6, MaxHorizontal7);

                        g.DrawLine(p, MaxHorizontal8, MaxHorizontal9);
                        g.DrawLine(p, MaxHorizontal9, MaxHorizontal11);
                        g.DrawLine(p, MaxHorizontal10, MaxHorizontal11);
                        g.DrawLine(p, MaxHorizontal8, MaxHorizontal10);
                    }
                    
                }
                #endregion
                #region  绘制最小化按钮
                if (showMiniBt)
                {
                    Point MiniHorizontal1 = new Point(MiniRect.Left + 10, Padding.Top / 2);
                    Point MiniHorizontal2 = new Point(MiniRect.Right - 10, Padding.Top / 2);
                    if (isOnMiniBt) g.FillRectangle(hoverBrush, MiniRect);//鼠标悬浮时绘制最小化按钮背景
                    g.DrawLine(p, MiniHorizontal1, MiniHorizontal2);
                }
                #endregion
                #region 绘制更多按钮
                if (showMoreBt)
                {
                    if (isOnMoreBt) g.FillRectangle(hoverBrush, MoreBtRect);
                    Point MoreTop1 = new Point(MoreBtRect.Left + 10, 12);
                    Point MoreTop2 = new Point(MoreBtRect.Right - 10, 12);
                    Point MoreBottom1 = new Point(MoreBtRect.Left + (MoreBtRect.Width / 2), this.Padding.Top - 13);
                    g.DrawLine(p, MoreTop1, MoreBottom1);
                    g.DrawLine(p, MoreTop2, MoreBottom1);

                }
                if (closeHoverBrush != null) closeHoverBrush.Dispose();
                if (hoverBrush != null) hoverBrush.Dispose();
                #endregion
            }
            #endregion
            #region 绘制标题文字


            if (showTitle)
            {
                // 1. 测量文字 (使用 TextRenderer 和 NoPadding 保证像素级精准)
                Size sf = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

                // 3. 计算垂直居中的 Y 坐标 (假设 titleHeight 是你的标题栏高度)
                int titleY = (titleHeight - sf.Height) / 2;

                // 4. 动态计算右侧/图标占用的按钮数量
                int rightButtonCount = ShowIcon ? 1 : 0;
                if (ControlBox)
                {
                    rightButtonCount++; // 关闭按钮
                    if (showMiniBt) rightButtonCount++;
                    if (showMaxBt) rightButtonCount++;
                    if (showMoreBt) rightButtonCount++;
                }

                // 5. 计算安全可用宽度 dd
                int dd = Width - (titleHeight * rightButtonCount);

                // 6. 计算居左模式的起始 X 坐标
                int leftX = (ShowIcon && Icon != null) ? IconRect.Right + 5 : 10;

                // 7. 计算绝对居中的 X 坐标
                int xx = (Width - sf.Width) / 2;

                // 8. 核心判断：留出 5 像素呼吸空间，超长则直接隐藏不绘制
                if (dd - 5 >= sf.Width)
                {
                    if (leftTitle)
                    {
                        // 【居左模式】
                        TextRenderer.DrawText(
                            g,
                            Text,
                            Font,
                            new Point(leftX, titleY),
                            p.Color,
                            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                        );
                    }
                    else
                    {
                        // 【居中模式：含防遮挡安全修正】
                        // 算出右侧真正占用的宽度（扣除掉算在总数里的图标）
                        int actualRightBtns = rightButtonCount - (ShowIcon ? 1 : 0);
                        int rightMargin = titleHeight * actualRightBtns;

                        // 计算最靠右的极限安全边界（保证不压住按钮，并留 5 像素间距）
                        int maxSafeX = Width - rightMargin - sf.Width - 5;

                        // 如果绝对居中的位置越界了，就强制往左拉回安全线
                        if (xx > maxSafeX)
                        {
                            xx = maxSafeX;
                        }

                        TextRenderer.DrawText(
                            g,
                            Text,
                            Font,
                            new Point(xx, titleY),
                            p.Color,
                            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                        );
                    }
                }
            }
            #endregion
            #region 绘制图标
            if (ShowIcon == true)
            {
                if (Icon == null) return;
                IconRect = new Rectangle(new Point(4, 4), new Size(this.Padding.Top - 8, this.Padding.Top - 8));
                g.DrawIcon(Icon, IconRect);

            }
            #endregion
            if (b != null) b.Dispose();
            if (p != null) p.Dispose();
            base.OnPaint(e);
        }



        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate(TitleRect);
            base.OnTextChanged(e);
        }

        private bool _isForceClose;
        private bool isClose = false;
        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            if (string.IsNullOrEmpty(ExitString))
            {
               if (animMs > 100) FormHelp.AnimateWindow(this.Handle, animMs, FormHelp.AW_BLEND | FormHelp.AW_HIDE);
                base.OnFormClosing(e);
                return;
            }
            if (isClose)
            {
                e.Cancel = true;
                return;
            }
            if (_isForceClose)
            {
                base.OnFormClosing(e);
                return;
            }
            
            e.Cancel = true;
            isClose = true;
            var res = await LModalOverlay.ShowAsync(this, ExitString, "提示", MessageBoxButtons.OKCancel);
            if (res == DialogResult.Yes || res == DialogResult.OK)
            {
                _isForceClose = true;
                if (animMs > 100 && this.IsHandleCreated)
                {
                    FormHelp.AnimateWindow(this.Handle, animMs, FormHelp.AW_BLEND | FormHelp.AW_HIDE);
                    // 等待动画播放完成，再真正关闭
                    await Task.Delay(animMs);
                }
                isClose = false;
                this.Close();
            }
            else
            {
                isClose = false;
                Invalidate();
            }
        }



        protected override void OnSizeChanged(EventArgs e)
        {
            CloseRect = new Rectangle(Width - Padding.Top, 0, Padding.Top, Padding.Top - 1);
            MaxRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
            if (showMaxBt == false)
            {
                MiniRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                MoreBtRect = showMiniBt ?
                    new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
            }
            else
            {
                MiniRect = new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                MoreBtRect = showMiniBt ?
                    new Rectangle(Width - Padding.Top * 4, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
            }
            IconRect = new Rectangle(new Point(4, 4), new Size(this.Padding.Top - 8, this.Padding.Top - 8));
            TitleRect = new Rectangle(0, 0, Width, titleHeight);


            Invalidate(TitleRect);
            base.OnSizeChanged(e);
        }

        private bool isOnCloseBt = false;
        private bool isOnMaxBt = false;
        private bool isOnMiniBt = false;
        private bool isOnMoreBt = false;

        protected override void OnMouseMove(MouseEventArgs e)
        {
            CloseRect = new Rectangle(Width - Padding.Top, 0, Padding.Top, Padding.Top - 1);
            MaxRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
            if (showMaxBt == false)
            {
                MiniRect = new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
                MoreBtRect = showMiniBt ?
                    new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 2, 0, Padding.Top, Padding.Top - 1);
            }
            else
            {
                MiniRect = new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
                MoreBtRect = showMiniBt ?
                    new Rectangle(Width - Padding.Top * 4, 0, Padding.Top, Padding.Top - 1) :
                    new Rectangle(Width - Padding.Top * 3, 0, Padding.Top, Padding.Top - 1);
            }



            if (ControlBox)
            {
                if (CloseRect.Contains(e.Location))
                {
                    isOnCloseBt = true;
                    isOnMaxBt = isOnMiniBt = isOnMoreBt = false;
                }
                else if (showMaxBt && MaxRect.Contains(e.Location))
                {
                    isOnMaxBt = true;
                    isOnCloseBt = isOnMiniBt = isOnMoreBt = false;
                }
                else if (showMiniBt && MiniRect.Contains(e.Location))
                {
                    isOnMiniBt = true;
                    isOnCloseBt = isOnMaxBt = isOnMoreBt = false;
                }
                else if (showMoreBt && MoreBtRect.Contains(e.Location))
                {
                    isOnCloseBt = isOnMaxBt = isOnMiniBt = false;
                    isOnMoreBt = true;
                }
                else
                {
                    isOnCloseBt = isOnMaxBt = isOnMiniBt = isOnMoreBt = false;
                    ReleaseCapture();
                    SendMessage(this.Handle, WM_SYSCOMMAND, SC_MOVE + HTCAPTION, 0);
                    base.OnMouseMove(e);
                }
            }else
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_SYSCOMMAND, SC_MOVE + HTCAPTION, 0);
            }
            Invalidate(TitleRect);
            base.OnMouseMove(e);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, Width, titleHeight);
            if (rect.Contains(e.Location))
            {
                bool b = !CloseRect.Contains(e.Location) && !MaxRect.Contains(e.Location) && !MiniRect.Contains(e.Location) && !MoreBtRect.Contains(e.Location);
                if (b && showMaxBt  && ControlBox) MaxButtonClick?.Invoke(this, e);
            }
            
            base.OnMouseDoubleClick(e);
        }
        /*

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
        private const int WM_SETREDRAW = 0x000B;

        protected override void OnResizeBegin(EventArgs e)
        {
            SendMessage(Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);
            base.OnResizeBegin(e);
        }

        protected override void OnResizeEnd(EventArgs e)
        {
            SendMessage(Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);
            Invalidate(true);
            base.OnResizeEnd(e);
        }
        */


        /// <summary>
        /// 防止闪烁以及任务栏最小化恢复
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_MINIMIZEBOX = 0x00020000; // Winuser.h中定义
                CreateParams cp = base.CreateParams;
                cp.Style |= WS_MINIMIZEBOX; // 允许最小化操作
                //cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
        private const int SC_MINIMIZE = 0xF020;
        [StructLayout(LayoutKind.Sequential)]
        private struct MINMAXINFO
        {
            public Point ptReserved;
            public Point ptMaxSize;
            public Point ptMaxPosition;
            public Point ptMinTrackSize;
            public Point ptMaxTrackSize;
        }
        private const int WM_GETMINMAXINFO = 0x0024;
        private const int WM_DISPLAYCHANGE = 0x007E;
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SYSCOMMAND)
            {
                //判断是否隐藏了最小化按钮，如果隐藏，则不允许点击任务栏最小化
                // 注意：必须加上 & 0xFFF0，屏蔽系统保留的低 4 位标志，防止拦截失败
                if ((m.WParam.ToInt32() & 0xFFF0) == SC_MINIMIZE && !showMiniBt)
                {
                    m.Result = IntPtr.Zero;
                    return; // 拦截后直接返回，不再往下执行
                }
            }
            if (m.Msg == WM_GETMINMAXINFO)
            {
                MINMAXINFO mmi = (MINMAXINFO)Marshal.PtrToStructure(m.LParam, typeof(MINMAXINFO));
                Screen screen = Screen.FromControl(this);
                Rectangle work = screen.WorkingArea;

                //最大化位置、尺寸
                mmi.ptMaxPosition = new Point(work.X, work.Y);
                mmi.ptMaxSize = new Point(work.Width, work.Height);

                // ======新增这一行：把.NET MinimumSize给到Win32结构体======
                mmi.ptMinTrackSize = new Point(this.MinimumSize.Width, this.MinimumSize.Height);

                Marshal.StructureToPtr(mmi, m.LParam, false);
                return;
            }
            if (m.Msg == WM_DISPLAYCHANGE)
            {
                Screen screen = Screen.FromControl(this);
                this.MaximumSize = screen.WorkingArea.Size;
                // 关键：给系统一个信号，让它下次查询最大化信息时重新拿WM_GETMINMAXINFO
                if (WindowState == FormWindowState.Maximized)
                {
                    // 不修改WindowState，只发送消息让窗口重新校验最大化区域
                    this.DefWndProc(ref m);
                }
                this.Invalidate();
            }
            const int WM_SIZE = 0x0005;
            if (m.Msg == WM_SIZE)
            {
                CheckWindowStateChange();
            }
            if (m.Msg == 0x084 && this.WindowState != FormWindowState.Maximized && allowResize)
            {
                Point lpint = new Point((int)m.LParam);
                lpint.Offset(-Left, -Top);
                Rectangle tBoder = new Rectangle(3, 0, Width - 6, 3);
                Rectangle lBorder = new Rectangle(0, 3, 3, Height - 6);
                Rectangle rBorder = new Rectangle(Width - 3, 3, 3, Height - 6);
                Rectangle bBorder = new Rectangle(3, Height - 3, Width - 6, 3);
                Rectangle tlBorder = new Rectangle(0, 0, 3, 3);
                Rectangle tbBorder = new Rectangle(0, Height - 3, 3, 3);
                Rectangle trBorder = new Rectangle(Width - 3, 0, 3, 3);
                Rectangle brBorder = new Rectangle(Width - 3, Height - 3, 3, 3);
                if (tBoder.Contains(lpint))//上-缩放
                {
                    m.Result = (IntPtr)0xC;
                    return;
                }
                else if (lBorder.Contains(lpint))//左-缩放
                {
                    m.Result = (IntPtr)0xA;
                    return;
                }
                else if (rBorder.Contains(lpint))//右-缩放
                {
                    m.Result = (IntPtr)0xB;
                    return;
                }
                else if (bBorder.Contains(lpint))//下-缩放
                {
                    m.Result = (IntPtr)0xF;
                    return;
                }
                else if (tlBorder.Contains(lpint))//左上-缩放
                {
                    m.Result = (IntPtr)0xD;
                    return;
                }
                else if (tbBorder.Contains(lpint))//左下-缩放
                {
                    m.Result = (IntPtr)0x10;
                    return;
                }
                else if (trBorder.Contains(lpint))//右上-缩放
                {
                    m.Result = (IntPtr)0xE;
                    return;
                }
                else if (brBorder.Contains(lpint))//右下-缩放
                {
                    m.Result = (IntPtr)0x11;
                    return;
                }
            }
            base.WndProc(ref m);
        }

        protected override void OnMouseLeave(EventArgs e)
        {

            isOnCloseBt = false;
            isOnMaxBt = false;
            isOnMiniBt = false;
            isOnMoreBt = false;
            Invalidate(TitleRect);
            base.OnMouseLeave(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            isOnCloseBt = false;
            isOnMaxBt = false;
            isOnMiniBt = false;
            Invalidate(TitleRect);
            base.OnLostFocus(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (ControlBox)
            {
                if (CloseRect.Contains(e.Location))
                {
                    CloseButtonClick?.Invoke(this, e);
                }
                else if (showMaxBt && MaxRect.Contains(e.Location))
                {
                    MaxButtonClick?.Invoke(this, e);
                }
                else if (showMiniBt && MiniRect.Contains(e.Location))
                {
                    MiniButtonClick?.Invoke(this, e);
                }
                else if (showMoreBt && MoreBtRect.Contains(e.Location))
                {
                    MoreBtClick?.Invoke(this, e);
                }
            }
            base.OnMouseDown(e);
        }

        #endregion
        #region 窗体移动
        [DllImport("user32.dll")]  //需添加using System.Runtime.InteropServices
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern bool SendMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);


        public const int WM_SYSCOMMAND = 0x0112;
        public const int SC_MOVE = 0xF010;
        public const int HTCAPTION = 0x0002;
        #endregion
        #region 自定义事件


        [Category("操作")]
        [Description("关闭按钮点击事件")]
        public event MouseEventHandler CloseButtonClick;

        [Category("操作")]
        [Description("最大化按钮点击事件")]
        public event MouseEventHandler MaxButtonClick;

        [Category("操作")]
        [Description("最小化按钮点击事件")]
        public event MouseEventHandler MiniButtonClick;

        [Category("操作")]
        [Description("更多按钮点击事件")]
        public event MouseEventHandler MoreBtClick;

        [Category("操作")]
        [Description("窗体FormWindowState改变事件")]
        public event EventHandler<WindowStateChangedEventArgs> WindowStateChanged;
        #endregion
        #region 自定义虚拟方法
        /// <summary>
        /// WindowsState改变时的方法
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnWindowStateChanged(WindowStateChangedEventArgs e)
        {
            Console.WriteLine(this.WindowState.ToString());
            WindowStateChanged?.Invoke(this, e);
        }
        #endregion
        private void CheckWindowStateChange()
        {
            var current = base.WindowState;
            if (current == _lastWindowState)
                return;

            var old = _lastWindowState;
            _lastWindowState = current;

            OnWindowStateChanged(new WindowStateChangedEventArgs(old, current));
        }
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // LForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.MinimumSize = new System.Drawing.Size(300, 200);
            this.Name = "LForm";
            this.ResumeLayout(false);

        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 取消订阅全局主题事件
                //ThemeManager.ThemeChanged -= OnGlobalThemeChanged;
                ThemeManager.Unregister(this);
            }
            base.Dispose(disposing);
        }

        public void OnThemeChanged()
        {
            // 如果用户没有手动去属性面板改过 TitleColor，就跟随全局主题
            if (!_useCustomTheme)
            {
                themeColor = ThemeManager.PrimaryColor;
                BackColor = ThemeManager.BackColor;
                Invalidate();
            }
        }
    }
}
