using LunHuiUI.LEventArgs;
using LunHuiUI.LHelps;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LunHuiUI.LForms
{
    public partial class ShadowForm : Form
    {
        #region
        [DllImport("user32.dll")]
        internal static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        [StructLayout(LayoutKind.Sequential)]
        internal struct WindowCompositionAttributeData
        {
            public WindowCompositionAttribute Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        internal enum WindowCompositionAttribute
        {
            WCA_ACCENT_POLICY = 19
        }

        internal enum AccentState
        {
            ACCENT_DISABLED = 0,
            ACCENT_ENABLE_GRADIENT = 1,
            ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
            ACCENT_ENABLE_BLURBEHIND = 3,
            ACCENT_INVALID_STATE = 4
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct AccentPolicy
        {
            public AccentState AccentState;
            public int AccentFlags;
            public int GradientColor;
            public int AnimationId;
        }

        internal void EnableBlur()
        {
            var accent = new AccentPolicy();
            var accentStructSize = Marshal.SizeOf(accent);
            accent.AccentState = AccentState.ACCENT_ENABLE_BLURBEHIND;

            var accentPtr = Marshal.AllocHGlobal(accentStructSize);
            Marshal.StructureToPtr(accent, accentPtr, false);

            var data = new WindowCompositionAttributeData();
            data.Attribute = WindowCompositionAttribute.WCA_ACCENT_POLICY;
            data.SizeOfData = accentStructSize;
            data.Data = accentPtr;

            SetWindowCompositionAttribute(this.Handle, ref data);

            Marshal.FreeHGlobal(accentPtr);
        }
        #endregion
        #region 窗体阴影
        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_MINIMIZEBOX = 0x00020000; // Winuser.h中定义
                CreateParams cp = base.CreateParams;
                cp.Style |= WS_MINIMIZEBOX; // 允许最小化操作
                //cp.ExStyle |= WS_MINIMIZEBOX;
                return cp;
            }
        }
        #region Structures

        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct MARGINS
        {
            public int leftWidth;
            public int rightWidth;
            public int topHeight;
            public int bottomHeight;
        }

        #endregion

        #region Methods

        #region Public

        [DllImport("dwmapi.dll")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

        [DllImport("dwmapi.dll")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("dwmapi.dll")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static extern int DwmIsCompositionEnabled(ref int pfEnabled);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static bool IsCompositionEnabled()
        {
            if (Environment.OSVersion.Version.Major < 6) return false;

            bool enabled;
            DwmIsCompositionEnabled(out enabled);

            return enabled;
        }

        #endregion

        #region Private

        [DllImport("dwmapi.dll")]
        private static extern int DwmIsCompositionEnabled(out bool enabled);

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
         );

        #endregion

        #region Overrides

        public void ApplyShadows(Form form)
        {
            var v = 2;

            DwmSetWindowAttribute(form.Handle, 2, ref v, 4);

            MARGINS margins = new MARGINS()
            {
                bottomHeight = 1,
                leftWidth = 0,
                rightWidth = 0,
                topHeight = 0
            };

            DwmExtendFrameIntoClientArea(form.Handle, ref margins);
        }

        #endregion

        #endregion

        #endregion

        public bool isShadow = true;
        public ShadowForm(bool isShadow = false)
        {
            InitializeComponent();
            BackColor = Color.Red;
            TransparencyKey = BackColor;
            FormBorderStyle = FormBorderStyle.None;
            this.MaximumSize = Screen.PrimaryScreen.WorkingArea.Size;
            //this.Size = new Size(1, 1);

            this.ShowInTaskbar = false;
            this.ShowIcon = false;

            this.FormClosing += ShadowForm_FormClosing;

            this.isShadow = isShadow;
            this.GotFocus += ShadowForm_GotFocus;
            Opacity = 0;
        }

        private void ShadowForm_GotFocus(object sender, EventArgs e)
        {
            //this.SendToBack();
        }

        private void ShadowForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Win32.AnimateWindow(this.Handle, 500, Win32.AW_BLEND | Win32.AW_HIDE | Win32.AW_BLEND);
        }

        private void ShadowForm_Load(object sender, EventArgs e)
        {
            OperatingSystem os = Environment.OSVersion;

            if (os.Version.Major >= 10 && isShadow == true/* && os.Version.Build >= 22000*/)
            {
                //EnableBlur();
            }
            else
            {
                BackColor = Color.Gray;
                this.Opacity = 0.5;
                this.Paint += ShadowForm_Paint;
            }
        }


        private int rounde = 10;

        //public MaterialSkinManager skinManager => MaterialSkinManager.Instance;

        [Category("外观")]
        [Description("圆角大小"), DefaultValue(false), Browsable(true)]
        public int Rounde
        {
            get { return rounde; }
            set
            {
                rounde = value;
                this.ResumeLayout(false);
                Invalidate();
                this.PerformLayout();
            }
        }

        private void ShadowForm_Paint(object sender, PaintEventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                GraphicsPath gp = RectangleHelp.CreateRoundedRectanglePath(this.ClientRectangle, rounde);
                Region region = new Region(gp);
                (sender as Control).Region = region;
                //gp = ImageHelper.CreateRoundedRectanglePathNew(this.ClientRectangle, panel_title.Height + 5);
                e.Graphics.DrawPath(new Pen(Color.Gray, 2), gp);
                gp.Dispose();
                region.Dispose();
            }
            else if (this.WindowState == FormWindowState.Maximized)
            {
                GraphicsPath gp = new GraphicsPath();
                gp.AddRectangle(new Rectangle(0, 0, Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height));
                Region region = new Region(gp);
                (sender as Control).Region = region;
                gp.Dispose();
                region.Dispose();
            }
        }

        private void ShadowForm_SizeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }
    }
}
