using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LunHuiUI.LHelps
{
    public static class FormHelp
    {
        /// <summary>
        /// 获取标题栏文字颜色
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static Color GetForeColor(Color color)
        {
            return color.R * 0.299 + color.G * 0.578 + color.B * 0.114 >= 192 ? Color.Black  : Color.White;
        }
        /// <summary>
        /// 获取是否使用浅色
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static bool GetLightTheme(Color color)
        {
            return color.R * 0.299 + color.G * 0.578 + color.B * 0.114 >= 192;
        }
        
        /// <summary>
        /// 根据基础色自动计算渐变的第二个颜色（亮色变暗，暗色变亮）
        /// </summary>
        /// <param name="baseColor">你的标题栏主色</param>
        /// <param name="intensity">变化强度（默认0.15，即15%的明暗变化，可自行调整0.05~0.3之间）</param>
        public static Color GetAutoGradientColor(Color baseColor, float intensity = 0.15f)
        {
            // 1. 计算人眼感知亮度 (W3C 标准公式)
            double luminance = (0.299 * baseColor.R + 0.587 * baseColor.G + 0.114 * baseColor.B);
            bool isLight = luminance > 128; // 大于 128 视为亮色

            // 2. 如果是亮色，让它变暗一点；如果是暗色，让它变亮一点
            float factor = isLight ? -intensity : intensity;

            // 3. 计算新的 RGB
            int r, g, b;
            if (factor > 0) // 变亮：向 255 靠近
            {
                r = baseColor.R + (int)((255 - baseColor.R) * factor);
                g = baseColor.G + (int)((255 - baseColor.G) * factor);
                b = baseColor.B + (int)((255 - baseColor.B) * factor);
            }
            else // 变暗：向 0 靠近
            {
                r = baseColor.R + (int)(baseColor.R * factor);
                g = baseColor.G + (int)(baseColor.G * factor);
                b = baseColor.B + (int)(baseColor.B * factor);
            }

            // 4. 防止超出 0-255 报错
            r = Math.Max(0, Math.Min(255, r));
            g = Math.Max(0, Math.Min(255, g));
            b = Math.Max(0, Math.Min(255, b));

            return Color.FromArgb(baseColor.A, r, g, b);
        }

        /// <summary>
        /// 纯粹的亮度调整（不自动反转），用于控件的交互状态（例如：悬浮变亮，按下变暗）
        /// </summary>
        /// <param name="baseColor">基础颜色</param>
        /// <param name="factor">正数变亮（最大1.0），负数变暗（最小-1.0）</param>
        public static Color AdjustBrightness(Color baseColor, float factor)
        {
            // 限制系数在 -1.0 到 1.0 之间
            factor = Math.Max(-1f, Math.Min(1f, factor));

            int r, g, b;

            if (factor > 0) // 明确变亮：向白色 (255) 靠近
            {
                r = baseColor.R + (int)((255 - baseColor.R) * factor);
                g = baseColor.G + (int)((255 - baseColor.G) * factor);
                b = baseColor.B + (int)((255 - baseColor.B) * factor);
            }
            else // 明确变暗：向黑色 (0) 靠近
            {
                r = baseColor.R + (int)(baseColor.R * factor);
                g = baseColor.G + (int)(baseColor.G * factor);
                b = baseColor.B + (int)(baseColor.B * factor);
            }

            // 安全边界限制，防止因为浮点数精度问题导致越界崩溃
            r = Math.Max(0, Math.Min(255, r));
            g = Math.Max(0, Math.Min(255, g));
            b = Math.Max(0, Math.Min(255, b));

            // 保留原有的 Alpha 透明度
            return Color.FromArgb(baseColor.A, r, g, b);
        }

        /// <summary>
        /// 窗体打开关闭动画
        /// </summary>
        /// <param name="hWnd">窗体句柄，通常是this.Handle</param>
        /// <param name="dwTime">动画持续时间，单位：**毫秒 (ms)**</param>
        /// <param name="dwFlags">动画标志位（可以按规则组合），例如：AW_BLEND | AW_HIDE</param>
        /// <returns></returns>
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool AnimateWindow(IntPtr hWnd, int dwTime, int dwFlags);

        // AnimateWindow 全部官方标志
        /// <summary>
        /// 滑动动画（默认是滚动，和AW_BLEND互斥）
        /// </summary>
        public const int AW_SLIDE = 0x00040000; // 滑动动画（默认是滚动，和AW_BLEND互斥）
        /// <summary>
        /// 激活窗口，一般用于显示，不要和AW_HIDE一起用
        /// </summary>
        public const int AW_ACTIVATE = 0x00020000; // 激活窗口，一般用于显示，不要和AW_HIDE一起用
        /// <summary>
        /// 淡入淡出
        /// </summary>
        public const int AW_BLEND = 0x00080000; // 淡入淡出
        /// <summary>
        /// 隐藏窗口（动画结束后隐藏，关闭动画必须带）
        /// </summary>
        public const int AW_HIDE = 0x00010000; // 隐藏窗口（动画结束后隐藏，关闭动画必须带）
        /// <summary>
        /// 从中心向外展开 \ 向内收缩
        /// </summary>
        public const int AW_CENTER = 0x00000010; // 从中心向外展开 / 向内收缩
        /// <summary>
        /// 从左
        /// </summary>
        public const int AW_LEFT = 0x00000001; // 从左
        /// <summary>
        /// 从右
        /// </summary>
        public const int AW_RIGHT = 0x00000002; // 从右
        /// <summary>
        /// 从上
        /// </summary>
        public const int AW_UP = 0x00000004; // 从上
        /// <summary>
        /// 从下
        /// </summary>
        public const int AW_DOWN = 0x00000008; // 从下

    }
}
