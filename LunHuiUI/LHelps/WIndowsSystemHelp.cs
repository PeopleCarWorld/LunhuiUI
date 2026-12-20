using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LunHuiUI.LHelps
{
    /// <summary>
    /// 获取系统信息类
    /// </summary>
    public static class WIndowsSystemHelp
    {
        /// <summary>
        /// 获取Windows版本
        /// </summary>
        /// <returns></returns>
        public static string GetWindowsVersion()
        {
            Version v = Environment.OSVersion.Version;
            uint major = (uint)v.Major;
            uint minor = (uint)v.Minor;
            uint build = (uint)v.Build;

            if (major < 6 || (major == 6 && minor == 0))
                return "Windows 7 or earlier";

            if (major == 6)
            {
                if (minor == 1) return "Windows 7";
                if (minor == 2) return "Windows 8";
                if (minor == 3) return "Windows 8.1";
            }

            if (major == 10)
            {
                if (build >= 22000)
                {
                    if (build >= 28000) return "Windows 11 26H1";
                    if (build >= 26300) return "Windows 11 26H2";
                    if (build >= 26200) return "Windows 11 25H2";
                    if (build >= 26100) return "Windows 11 24H2";
                    if (build >= 22631) return "Windows 11 23H2";
                    if (build >= 22621) return "Windows 11 22H2";
                    return "Windows 11 21H2";
                }

                switch (build)
                {
                    case 17763: return "Windows 10 1809";
                    case 18362: return "Windows 10 1903";
                    case 18363: return "Windows 10 1909";
                    case 19041: return "Windows 10 2004";
                    case 19042: return "Windows 10 20H2";
                    case 19043: return "Windows 10 21H1";
                    case 19044: return "Windows 10 21H2";
                    case 19045: return "Windows 10 22H2";
                    default:
                        return build < 17763
                            ? "Windows 10 Older"
                            : $"Windows 10 Unknown (Build {build})";
                }
            }

            return $"Unknown (NT {major}.{minor}, Build {build})";
        }


        [DllImport("kernel32.dll")]
        private static extern bool GetProductInfo(uint dwOSMajorVersion, uint dwOSMinorVersion, uint dwSpMajorVersion, uint dwSpMinorVersion, out uint pdwReturnedProductType);
        /// <summary>
        /// 获取Windows（家庭版、专业版）信息
        /// </summary>
        /// <returns></returns>
        public static string GetWindowsEditionName()
        {
            var v = Environment.OSVersion.Version;
            uint major = (uint)v.Major;
            uint minor = (uint)v.Minor;
            uint sku = 0;

            try
            {
                GetProductInfo(major, minor, 0, 0, out sku);
            }
            catch
            {
                return "Unknown Edition";
            }

            switch (sku)
            {
                case 1: return "旗舰版";
                case 2: return "家庭基础版";
                case 3: return "家庭高级版";
                case 4: return "企业版";
                case 27: return "企业版 N";
                case 48: return "专业版";
                case 49: return "专业版 N";
                case 98: return "家庭版 N";
                case 100: return "家庭单语言版";
                case 101: return "家庭版";
                case 121: return "教育版";
                case 161: return "专业工作站版";
                default: return $"Unknown SKU({sku})";
            }
        }

    }
}
