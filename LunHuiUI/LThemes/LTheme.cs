using LunHuiUI.LHelps;
using LunHuiUI.LInterfaces;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace LunHuiUI.LThemes
{
    public enum ThemeColor
    {
        Red,
        Orange,
        Yellow,
        Green,
        Cyan,
        Blue, // 默认蓝色
        Purple,
        Black,
        White
    }

    public static class ThemeManager
    {
        /// <summary>
        /// 默认蓝色 (30, 136, 229)
        /// </summary>
        public static ThemeColor CurrentTheme { get; private set; } = ThemeColor.Blue;

        /// <summary>
        /// 当前主色调
        /// </summary>
        public static Color PrimaryColor { get; private set; } = Color.FromArgb(30, 136, 229);
        /// <summary>
        /// 当前主色调的背景颜色
        /// </summary>
        public static Color BackColor { get; private set; } = Color.FromArgb(225, 239, 251);
        /// <summary>
        /// 当前色调的标题字体颜色
        /// </summary>
        public static Color TitleForeColor { get; private set; } = Color.White;

        /// <summary>
        /// 当前色调的主字体颜色
        /// </summary>
        public static Color ForeColor { get; private set; } = Color.Black;
        ///
        /// 主题改变时触发的事件
        /// 
        public static event EventHandler ThemeChanged;

        public static readonly List<LThemeInterface> list = new List<LThemeInterface>();
        /// <summary>
        /// 注册主题
        /// </summary>
        /// <param name="control"></param>
        public static void Register(LThemeInterface control)
        {
            if (control == null)
                throw new ArgumentNullException(nameof(control));

            if (!list.Contains(control))
            {
                list.Add(control);
            }
        }
        /// <summary>
        /// 销毁主题
        /// </summary>
        /// <param name="control"></param>
        public static void Unregister(LThemeInterface control)
        {
            if (control == null)
                throw new ArgumentNullException(nameof(control));

            list.Remove(control);
        }

        /// <summary>
        /// 切换全局主题
        /// </summary>
        public static void SetTheme(ThemeColor theme)
        {
            CurrentTheme = theme;
            PrimaryColor = GetColorByTheme(theme);
            BackColor = FormHelp.AdjustBrightness(PrimaryColor, 0.87F);
            TitleForeColor = FormHelp.GetForeColor(PrimaryColor);
            ForeColor = FormHelp.GetForeColor(BackColor);
            Console.WriteLine(ForeColor.R + "," + ForeColor.G + "," + ForeColor.B);
            //循环调用OnThemeChanged更换主题
            foreach (LThemeInterface item in list)
            {
                if (item!= null)
                {
                    item.OnThemeChanged();
                }
            }
            // 通知所有存活的窗体重绘
            //ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        private static Color GetColorByTheme(ThemeColor theme)
        {
            switch (theme)
            {
                case ThemeColor.Red: return Color.FromArgb(244, 67, 54);
                case ThemeColor.Orange: return Color.FromArgb(255, 152, 0);
                case ThemeColor.Yellow: return Color.Yellow;
                case ThemeColor.Green: return Color.FromArgb(76, 175, 80);
                case ThemeColor.Cyan: return Color.FromArgb(0, 188, 212);
                case ThemeColor.Purple: return Color.FromArgb(156, 39, 176);
                case ThemeColor.Black: return Color.FromArgb(33, 33, 33);
                case ThemeColor.White: return Color.FromArgb(240, 240, 240);
                case ThemeColor.Blue:
                default: return Color.FromArgb(30, 136, 229);
            }
        }
    }
}