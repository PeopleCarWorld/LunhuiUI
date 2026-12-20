using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using LunHuiUI.LEventArgs;
using LunHuiUI.LHelps;

namespace LunHuiUI.LForms
{
    public partial class LForm2 : Form
    {
        #region Win32 API
        [DllImport("dwmapi.dll")]
        private static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [StructLayout(LayoutKind.Sequential)]
        private struct MARGINS
        {
            public int Left;
            public int Right;
            public int Top;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NCCALCSIZE_PARAMS
        {
            public RECT rgrc0;
            public RECT rgrc1;
            public RECT rgrc2;
        }

        private const int WM_NCHITTEST = 0x0084;
        private const int WM_NCCALCSIZE = 0x0083;
        private const int HTCLIENT = 1;
        private const int HTCAPTION = 2;
        private const int HTTOP = 12;
        private const int HTBOTTOM = 15;
        private const int HTLEFT = 10;
        private const int HTRIGHT = 11;
        private const int HTTOPLEFT = 13;
        private const int HTTOPRIGHT = 14;
        private const int HTBOTTOMLEFT = 16;
        private const int HTBOTTOMRIGHT = 17;

        private const int DWMWA_NCRENDERING_POLICY = 2;
        private const int DWMNCRP_DISABLED = 1;
        private const uint SWP_FRAMECHANGED = 0x0020;
        private const uint SWP_NOMOVE = 0x0001;
        private const uint SWP_NOSIZE = 0x0002;
        #endregion

        #region 公开外观属性
        [Category("LForm外观")]
        [Description("是否显示标题栏更多按钮"), DefaultValue(false), Browsable(true)]
        public bool ShowMoreBt
        {
            get => showMoreBt;
            set
            {
                showMoreBt = value;
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("标题栏高度"), DefaultValue(32), Browsable(true)]
        public int TitleHeight
        {
            get => titleHeight;
            set
            {
                int val = Math.Max(18, value);
                if (titleHeight == val) return;
                titleHeight = val;
                //UpdateDwmFrame();
            }
        }

        [Category("LForm外观")]
        [Description("标题栏颜色"), Browsable(true)]
        public Color TitleColor
        {
            get => titleColor;
            set
            {
                titleColor = value;
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("边框大小"), DefaultValue(1), Browsable(true)]
        public int BorderWidth
        {
            get => borderWidth;
            set
            {
                borderWidth = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("是否显示标题栏最大化按钮"), DefaultValue(true), Browsable(true)]
        public bool ShowMaxBt
        {
            get => showMaxBt;
            set
            {
                showMaxBt = value;
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("是否显示标题栏最小化按钮"), DefaultValue(true), Browsable(true)]
        public bool ShowMiniBt
        {
            get => showMiniBt;
            set
            {
                showMiniBt = value;
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("是否显示窗体边框"), DefaultValue(false), Browsable(true)]
        public bool ShowBorder
        {
            get => showBorder;
            set
            {
                showBorder = value;
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("是否使用渐变色"), DefaultValue(true), Browsable(true)]
        public bool IsGradient
        {
            get => isGradient;
            set
            {
                isGradient = value;
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("是否显示窗体标题文字"), DefaultValue(true), Browsable(true)]
        public bool ShowTitle
        {
            get => showTitle;
            set
            {
                showTitle = value;
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("是否显示窗体阴影"), DefaultValue(true), Browsable(true)]
        public bool ShowShadow
        {
            get => showShadow;
            set
            {
                if (showShadow == value) return;
                showShadow = value;
                DwmShadowNative.ApplyDwmShadow(this,showShadow);
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("窗体标题位置（true为居左，false居中）"), DefaultValue(true), Browsable(true)]
        public bool LeftTitle
        {
            get => leftTitle;
            set
            {
                leftTitle = value;
                Invalidate();
            }
        }

        [Category("LForm外观")]
        [Description("渐变强度。0 表示无渐变（纯色），0.4 表示强渐变"), DefaultValue(0.4f), Browsable(true)]
        public float GradientIntensity
        {
            get => intensity;
            set
            {
                intensity = Math.Max(0f, Math.Min(0.4f, value));
                Invalidate();
            }
        }
        #endregion

        #region 私有字段
        private float intensity = 0.4f;
        private bool showMoreBt = false;
        private bool showMiniBt = true;
        private bool showMaxBt = true;
        private bool showBorder = false;
        private bool isGradient = true;
        private bool showTitle = true;
        private bool showShadow = true;
        private bool leftTitle = true;

        private int titleHeight = 32;
        private Color titleColor = Color.FromArgb(30, 130, 220);
        private int borderWidth = 1;
        private const int ResizeBorder = 8;

        private Rectangle _rcClose;
        private Rectangle _rcMax;
        private Rectangle _rcMin;
        private Rectangle _rcMore;
        private Rectangle _rcIcon;

        private enum CaptionBtn { None, Close, MaxRestore, Min, More }
        private CaptionBtn _hoverBtn = CaptionBtn.None;
        #endregion

        #region 重写隐藏属性
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FormBorderStyle FormBorderStyle
        {
            get => base.FormBorderStyle;
            set => base.FormBorderStyle = FormBorderStyle.Sizable;
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool ControlBox
        {
            get => base.ControlBox;
            set { }
        }

        public new bool ShowIcon
        {
            get => base.ShowIcon;
            set
            {
                base.ShowIcon = value;
                Invalidate();
            }
        }
        #endregion

        public LForm2()
        {
            InitializeComponent();
            base.FormBorderStyle = FormBorderStyle.Sizable;
            base.ControlBox = false;
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Font = new Font("微软雅黑", 9F);
            MinimumSize = new Size(400, 300);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int disableNcRender = DWMNCRP_DISABLED;
            DwmSetWindowAttribute(Handle, DWMWA_NCRENDERING_POLICY, ref disableNcRender, 4);
            //UpdateDwmFrame();
            DwmShadowNative.ApplyDwmShadow(this, showShadow);
        }

        //private void UpdateDwmFrame()
        //{
        //    if (!IsHandleCreated) return;
        //    MARGINS margin = new MARGINS { Left = 0, Right = 0, Top = titleHeight, Bottom = 0 };
        //    DwmExtendFrameIntoClientArea(Handle, ref margin);
        //    SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, SWP_FRAMECHANGED | SWP_NOMOVE | SWP_NOSIZE);
        //    Invalidate();
        //}
        private const int WVR_REDRAW = 0x0800;
        private const int WM_ERASEBKGND = 0x0014;
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCCALCSIZE)
            {
                if (m.WParam != IntPtr.Zero)
                {
                    NCCALCSIZE_PARAMS ncc = (NCCALCSIZE_PARAMS)Marshal.PtrToStructure(m.LParam, typeof(NCCALCSIZE_PARAMS));

                    // 普通窗口：把全部区域转成客户区
                    // 最大化：不修改 rgrc0，避免最大化黑屏
                    if (WindowState != FormWindowState.Maximized)
                    {
                        ncc.rgrc0 = ncc.rgrc1;
                    }

                    Marshal.StructureToPtr(ncc, m.LParam, true);

                    // 关键：不返回 WVR_REDRAW，返回 0
                    m.Result = IntPtr.Zero;
                    return;
                }
            }

            if (m.Msg == WM_ERASEBKGND)
            {
                m.Result = IntPtr.Zero;
                return;
            }

            if (m.Msg == WM_NCHITTEST)
            {
                Point mouse = PointToClient(new Point(m.LParam.ToInt32() & 0xFFFF, m.LParam.ToInt32() >> 16));
                int w = ClientRectangle.Width;
                int h = ClientRectangle.Height;

                if (_rcClose.Contains(mouse)) { m.Result = (IntPtr)HTCLIENT; return; }
                if (_rcMax.Contains(mouse)) { m.Result = (IntPtr)HTCLIENT; return; }
                if (_rcMin.Contains(mouse)) { m.Result = (IntPtr)HTCLIENT; return; }
                if (_rcMore.Contains(mouse)) { m.Result = (IntPtr)HTCLIENT; return; }

                if (mouse.Y < titleHeight)
                {
                    m.Result = (IntPtr)HTCAPTION;
                    return;
                }

                if (WindowState == FormWindowState.Maximized)
                {
                    m.Result = (IntPtr)HTCLIENT;
                    return;
                }

                if (mouse.Y < ResizeBorder)
                {
                    if (mouse.X < ResizeBorder) { m.Result = (IntPtr)HTTOPLEFT; return; }
                    if (mouse.X > w - ResizeBorder) { m.Result = (IntPtr)HTTOPRIGHT; return; }
                    m.Result = (IntPtr)HTTOP;
                    return;
                }

                if (mouse.Y > h - ResizeBorder)
                {
                    if (mouse.X < ResizeBorder) { m.Result = (IntPtr)HTBOTTOMLEFT; return; }
                    if (mouse.X > w - ResizeBorder) { m.Result = (IntPtr)HTBOTTOMRIGHT; return; }
                    m.Result = (IntPtr)HTBOTTOM;
                    return;
                }

                if (mouse.X < ResizeBorder) { m.Result = (IntPtr)HTLEFT; return; }
                if (mouse.X > w - ResizeBorder) { m.Result = (IntPtr)HTRIGHT; return; }

                m.Result = (IntPtr)HTCLIENT;
                return;
            }

            base.WndProc(ref m);
        }

        [DllImport("user32.dll")]
        private static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

        [StructLayout(LayoutKind.Sequential)]
        private struct WINDOWPLACEMENT
        {
            public int length;
            public int flags;
            public int showCmd;
            public Point ptMinPosition;
            public Point ptMaxPosition;
            public RECT rcNormalPosition;
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle clientRect = ClientRectangle;
            int th = titleHeight;
            int bw = borderWidth;
            Color c1 = titleColor;
            Color c2 = FormHelp.GetAutoGradientColor(c1, intensity);
            Color foreColor = FormHelp.GetForeColor(c1);

            Rectangle titleBar = new Rectangle(0, 0, clientRect.Width, th);
            Brush titleBrush;
            if (isGradient)
            {
                titleBrush = new LinearGradientBrush(titleBar, c1, c2, LinearGradientMode.Horizontal);
            }
            else
            {
                titleBrush = new SolidBrush(c1);
            }
            using (titleBrush)
            {
                g.FillRectangle(titleBrush, titleBar);
            }

            Rectangle clientBg = new Rectangle(0, th, clientRect.Width, clientRect.Height - th);
            using (SolidBrush bgBrush = new SolidBrush(BackColor))
            {
                g.FillRectangle(bgBrush, clientBg);
            }

            int btnW = th;
            int x = clientRect.Width;
            x -= btnW; _rcClose = new Rectangle(x, 0, btnW, btnW);
            x -= btnW; _rcMax = new Rectangle(x, 0, btnW, btnW);
            x -= btnW; _rcMin = new Rectangle(x, 0, btnW, btnW);
            if (showMoreBt) { x -= btnW; _rcMore = new Rectangle(x, 0, btnW, btnW); }
            _rcIcon = new Rectangle(6, 6, th - 12, th - 12);

            // 悬停底色
            if (_hoverBtn == CaptionBtn.Close)
                using (SolidBrush br = new SolidBrush(Color.FromArgb(180, Color.Red))) g.FillRectangle(br, _rcClose);
            else if (_hoverBtn == CaptionBtn.MaxRestore && showMaxBt)
            {
                int gray = c1.R * 299 + c1.G * 578 + c1.B * 114;
                Color hc = gray >= 129000 ? Color.FromArgb(50, Color.Black) : Color.FromArgb(100, Color.White);
                using (SolidBrush br = new SolidBrush(hc)) g.FillRectangle(br, _rcMax);
            }
            else if (_hoverBtn == CaptionBtn.Min && showMiniBt)
            {
                int gray = c1.R * 299 + c1.G * 578 + c1.B * 114;
                Color hc = gray >= 129000 ? Color.FromArgb(50, Color.Black) : Color.FromArgb(100, Color.White);
                using (SolidBrush br = new SolidBrush(hc)) g.FillRectangle(br, _rcMin);
            }

            // 图标自适应
            using (Pen p = new Pen(foreColor, 1.2f))
            {
                int pad = Math.Max(6, th / 4);
                g.DrawLine(p, _rcClose.Left + pad, _rcClose.Top + pad, _rcClose.Right - pad, _rcClose.Bottom - pad);
                g.DrawLine(p, _rcClose.Right - pad, _rcClose.Top + pad, _rcClose.Left + pad, _rcClose.Bottom - pad);

                if (showMaxBt)
                {
                    if (WindowState == FormWindowState.Normal)
                        g.DrawRectangle(p, _rcMax.Left + pad, _rcMax.Top + pad, _rcMax.Width - pad * 2, _rcMax.Height - pad * 2);
                    else
                    {
                        g.DrawRectangle(p, _rcMax.Left + pad + 2, _rcMax.Top + pad, _rcMax.Width - pad * 2 - 2, _rcMax.Height - pad * 2);
                        g.DrawRectangle(p, _rcMax.Left + pad, _rcMax.Top + pad + 2, _rcMax.Width - pad * 2 - 2, _rcMax.Height - pad * 2);
                    }
                }
                if (showMiniBt)
                {
                    int cy = _rcMin.Top + _rcMin.Height / 2;
                    g.DrawLine(p, _rcMin.Left + pad, cy, _rcMin.Right - pad, cy);
                }
            }

            if (ShowIcon && Icon != null) g.DrawIcon(Icon, _rcIcon);

            if (showTitle)
            {
                Size textSize = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                int titleY = (th - textSize.Height) / 2;
                int rightUsed = btnW;
                if (showMaxBt) rightUsed += btnW;
                if (showMiniBt) rightUsed += btnW;
                if (showMoreBt) rightUsed += btnW;
                int leftStart = ShowIcon ? _rcIcon.Right + 6 : 10;
                int availW = clientRect.Width - rightUsed - leftStart - 10;
                Rectangle textDrawRect;
                if (leftTitle)
                    textDrawRect = new Rectangle(leftStart, titleY, availW, textSize.Height);
                else
                {
                    int cx = (clientRect.Width - textSize.Width) / 2;
                    int maxRight = clientRect.Width - rightUsed - 8;
                    if (cx + textSize.Width > maxRight) cx = maxRight - textSize.Width;
                    textDrawRect = new Rectangle(cx, titleY, availW, textSize.Height);
                }
                TextRenderer.DrawText(g, Text, Font, textDrawRect, foreColor, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            if (showBorder && bw > 0)
            {
                using (Pen borderPen = new Pen(c1, bw))
                {
                    Rectangle frameRect = new Rectangle(bw / 2, bw / 2, clientRect.Width - bw, clientRect.Height - bw);
                    g.DrawRectangle(borderPen, frameRect);
                }
            }
        }


        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            CaptionBtn curHover = CaptionBtn.None;
            if (_rcClose.Contains(e.Location)) curHover = CaptionBtn.Close;
            else if (_rcMax.Contains(e.Location) && showMaxBt) curHover = CaptionBtn.MaxRestore;
            else if (_rcMin.Contains(e.Location) && showMiniBt) curHover = CaptionBtn.Min;
            else if (_rcMore.Contains(e.Location) && showMoreBt) curHover = CaptionBtn.More;
            if (_hoverBtn != curHover) { _hoverBtn = curHover; Invalidate(); }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (_rcClose.Contains(e.Location)) { Close(); return; }
                if (_rcMax.Contains(e.Location) && showMaxBt)
                {
                    WindowState = WindowState == FormWindowState.Normal ? FormWindowState.Maximized : FormWindowState.Normal;
                    return;
                }
                if (_rcMin.Contains(e.Location) && showMiniBt) { WindowState = FormWindowState.Minimized; return; }
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverBtn != CaptionBtn.None) { _hoverBtn = CaptionBtn.None; Invalidate(); }
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // 从最大化还原到普通状态时，强制刷新窗口矩形
            if (WindowState == FormWindowState.Normal)
            {
                WINDOWPLACEMENT wp = new WINDOWPLACEMENT();
                wp.length = Marshal.SizeOf(wp);
                GetWindowPlacement(Handle, ref wp);

                // 用 rcNormalPosition 重新设置窗口位置和大小
                SetBounds(wp.rcNormalPosition.Left,
                          wp.rcNormalPosition.Top,
                          wp.rcNormalPosition.Right - wp.rcNormalPosition.Left,
                          wp.rcNormalPosition.Bottom - wp.rcNormalPosition.Top);
            }

            Invalidate(true);
        }


        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.White;
            this.ClientSize = new Size(800, 500);
            this.Font = new Font("微软雅黑", 9F);
            this.Name = "LForm2";
            this.ResumeLayout(false);
        }
    }
}
