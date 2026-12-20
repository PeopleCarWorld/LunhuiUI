using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LunHuiUI.LHelps
{
    public static class RectangleHelp
    {
        /// <summary>
        /// 在Rectangle矩形区域绘制从内向外扩散的渐变色阴影
        /// </summary>
        /// <param name="g"></param>
        /// <param name="rec"></param>
        /// <param name="cornerRadius"></param>
        public static void DrawShadow(Graphics g, Rectangle rec,int cornerRadius)
        {
            using (GraphicsPath gp = RectangleHelp.CreateRoundedRectanglePath(rec, cornerRadius * 1))
            using (PathGradientBrush pb = new PathGradientBrush(gp))
            {
                pb.CenterColor = Color.Black;
                pb.SurroundColors = new Color[] { Color.Transparent };
                g.FillPath(pb, gp);
            }
        }
        /// <summary>
        /// 获取左右上角圆角矩形区域
        /// </summary>
        /// <param name="rect">矩形区域</param>
        /// <param name="cornerRadius">圆角大小</param>
        /// <returns></returns>
        public static GraphicsPath CreateTopRoundedRectanglePath(Rectangle rect, float cornerRadius)
        {
            cornerRadius /= 2;
            int maxRadius = Math.Min(rect.Width, rect.Height) / 2;
            if (cornerRadius > maxRadius)
                cornerRadius = maxRadius;

            var path = new GraphicsPath();
            if (cornerRadius <= 0)
            {
                path.AddRectangle(rect);
            }
            else
            {
                float d = cornerRadius * 2;
                path = new GraphicsPath();

                // 左上圆角
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                // 右上圆角
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);

                // 直接拉直线到右下角、左下角
                path.AddLine(rect.Right, rect.Bottom - 1, rect.X, rect.Bottom - 1);//减掉1防止绘制时底部模糊

                path.CloseFigure();
            }


            return path;
        }

        /// <summary>
        /// 获取圆角矩形区域
        /// </summary>
        /// <param name="rect">矩形区域</param>
        /// <param name="cornerRadius">圆角大小</param>
        /// <returns></returns>
        public static GraphicsPath CreateRoundedRectanglePath(Rectangle rect, float cornerRadius)
        {
            cornerRadius /= 2;

            int maxRadius = Math.Min(rect.Width, rect.Height) / 2;
            if (cornerRadius > maxRadius)
            {
                cornerRadius = maxRadius;
            }

            // 如果半径太小，直接画直角
            if (cornerRadius <= 0)
            {
                GraphicsPath rectPath = new GraphicsPath();
                rectPath.AddRectangle(rect);
                return rectPath;
            }

            float d = cornerRadius * 2; // 直径
            GraphicsPath roundedRect = new GraphicsPath();

            // 3. 只画四个圆弧，系统会自动用直线把它们连起来
            roundedRect.AddArc(rect.X, rect.Y, d, d, 180, 90); // 左上
            roundedRect.AddArc(rect.Right - d, rect.Y, d, d, 270, 90); // 右上
            roundedRect.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90); // 右下
            roundedRect.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90); // 左下

            roundedRect.CloseFigure();
            return roundedRect;
        }
        /// <summary>
        /// 获取圆角矩形区域
        /// </summary>
        /// <param name="rect">矩形区域</param>
        /// <param name="cornerRadius">圆角大小</param>
        /// <returns></returns>
        public static GraphicsPath CreateRoundedRectanglePathNew(Rectangle rect, int cornerRadius)
        {
            int diameter = cornerRadius;
            Rectangle arcRect = new Rectangle(rect.Location, new Size(diameter, diameter));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(arcRect, 180, 90);
            arcRect.X = rect.Right - diameter - 1;
            path.AddArc(arcRect, 270, 90);
            arcRect.Y = rect.Bottom - diameter - 1;
            path.AddArc(arcRect, 0, 90);
            arcRect.X = rect.Left;
            path.AddArc(arcRect, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
