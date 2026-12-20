using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace LunHuiUI.LHelps
{
    /// <summary>
    /// 阴影绘制辅助类（生成从内到外渐变的圆角阴影缓存位图）
    /// </summary>
    public static class LShadowHelp
    {
        /// <summary>
        /// 生成带渐变阴影的缓存位图
        /// </summary>
        public static Bitmap BuildShadowBitmap(
            Rectangle bounds,
            int cornerRadius,
            int shadowMargin,
            Color shadowColor,
            int shadowLayers = 0)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0 || shadowMargin <= 0)
                return null;

            Bitmap bmp = new Bitmap(bounds.Width, bounds.Height);
            using (Graphics sg = Graphics.FromImage(bmp))
            {
                sg.SmoothingMode = SmoothingMode.AntiAlias;

                int layers = shadowLayers > 0 ? shadowLayers : Math.Max(2, shadowMargin);

                for (int i = layers; i >= 1; i--)
                {
                    int alpha = (int)(shadowColor.A * (1f - (float)(i - 1) / layers));
                    if (alpha <= 0) continue;

                    Rectangle shadowRect = new Rectangle(
                        shadowMargin - i,
                        shadowMargin - i,
                        bounds.Width - (shadowMargin - i) * 2,
                        bounds.Height - (shadowMargin - i) * 2);

                    using (GraphicsPath shadowPath = RectangleHelp.CreateRoundedRectanglePath(shadowRect, cornerRadius + i))
                    using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(alpha, shadowColor)))
                    {
                        sg.FillPath(shadowBrush, shadowPath);
                    }
                }
            }
            return bmp;
        }

        /// <summary>
        /// 直接在 Graphics 上画渐变阴影（无缓存版本，可选）
        /// </summary>
        public static void DrawShadow(
            Graphics g,
            Rectangle bounds,
            int cornerRadius,
            int shadowMargin,
            Color shadowColor,
            int shadowLayers = 0)
        {
            if (g == null || bounds.Width <= 0 || bounds.Height <= 0 || shadowMargin <= 0)
                return;

            int layers = shadowLayers > 0 ? shadowLayers : Math.Max(2, shadowMargin);

            for (int i = layers; i >= 1; i--)
            {
                int alpha = (int)(shadowColor.A * (1f - (float)(i - 1) / layers));
                if (alpha <= 0) continue;

                Rectangle shadowRect = new Rectangle(
                    bounds.X + (shadowMargin - i),
                    bounds.Y + (shadowMargin - i),
                    bounds.Width - (shadowMargin - i) * 2,
                    bounds.Height - (shadowMargin - i) * 2);

                using (GraphicsPath shadowPath = RectangleHelp.CreateRoundedRectanglePath(shadowRect, cornerRadius + i))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(alpha, shadowColor)))
                {
                    g.FillPath(shadowBrush, shadowPath);
                }
            }
        }
    }
}