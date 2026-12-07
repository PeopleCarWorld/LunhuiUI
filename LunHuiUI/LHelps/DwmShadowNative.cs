using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LunHuiUI.LHelps
{
    public static class DwmShadowNative
    {
        #region Win32 API
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [StructLayout(LayoutKind.Sequential)]
        private struct MARGINS
        {
            public int cxLeftWidth;
            public int cxRightWidth;
            public int cyTopHeight;
            public int cyBottomHeight;
        }

        private const int DWMWA_NCRENDERING_POLICY = 2;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;

        public const int WM_DWMCOMPOSITIONCHANGED = 0x031E;
        #endregion

        #region 枚举
        private enum DWMNCRENDERINGPOLICY
        {
            UseWindowStyle = 0,
            Disabled = 1,
            Enabled = 2
        }

        public enum DwmCornerPreference
        {
            Default = 0,
            DoNotRound = 1,
            Round = 2,
            RoundSmall = 3
        }
        #endregion

        #region 版本判断
        public static bool IsDwmSupported => Environment.OSVersion.Version.Major >= 6;

        public static bool IsWin11NativeRoundSupported
        {
            get
            {
                var v = Environment.OSVersion.Version;
                return v.Major >= 10 && v.Build >= 22000;
            }
        }
        #endregion

        #region 公开方法
        /// <summary>
        /// 应用 DWM 原生阴影（1px 极小边距，几乎不占用客户区）
        /// </summary>
        /// <param name="form">目标窗体</param>
        /// <param name="show">是否显示阴影</param>
        public static void ApplyDwmShadow(this Form form, bool show)
        {
            if (!IsDwmSupported || !form.IsHandleCreated)
            {
                if (!form.IsHandleCreated)
                    form.Load += (s, e) => ApplyDwmShadow(form, show);
                return;
            }

            IntPtr hWnd = form.Handle;

            // 1. 设置非客户区渲染策略
            int policy = (int)(show ? DWMNCRENDERINGPOLICY.Enabled : DWMNCRENDERINGPOLICY.Disabled);
            DwmSetWindowAttribute(hWnd, DWMWA_NCRENDERING_POLICY, ref policy, Marshal.SizeOf(policy));

            // 2. 扩展边距：开启时仅 1px 通道触发阴影，关闭时置 0
            MARGINS margins = show
                ? new MARGINS { cxLeftWidth = 1, cxRightWidth = 1, cyTopHeight = 1, cyBottomHeight = 1 }
                : new MARGINS { cxLeftWidth = 0, cxRightWidth = 0, cyTopHeight = 0, cyBottomHeight = 0 };

            DwmExtendFrameIntoClientArea(hWnd, ref margins);

            // 3. Win11 附加原生圆角
            if (IsWin11NativeRoundSupported)
            {
                //int corner = (int)(show ? DwmCornerPreference.Round : DwmCornerPreference.DoNotRound);
                //DwmSetWindowAttribute(hWnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, Marshal.SizeOf(corner));

                int corner = (int)DwmCornerPreference.DoNotRound;
                DwmSetWindowAttribute(hWnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, sizeof(int));
            }

            form.Refresh();
        }

        /// <summary>
        /// 单独设置 Win11 原生圆角样式
        /// </summary>
        public static void SetWin11Corner(this Form form, DwmCornerPreference preference)
        {
            if (!IsWin11NativeRoundSupported || !form.IsHandleCreated) return;
            int value = (int)preference;
            DwmSetWindowAttribute(form.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref value, Marshal.SizeOf(value));
        }
        #endregion
    }
}
