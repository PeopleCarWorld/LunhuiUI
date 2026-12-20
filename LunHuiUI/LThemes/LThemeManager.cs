using LunHuiUI.LEnums;
using LunHuiUI.LEventArgs;
using LunHuiUI.LHelps;
using LunHuiUI.LInterfaces;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace LunHuiUI.LThemes
{

    public static class LThemeManager
    {
        /// <summary>
        /// 默认蓝色 (30, 136, 229)
        /// </summary>
        public static LThemeColor CurrentTheme { get; private set; } = LThemeColor.Blue;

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

        /// <summary>
        /// 控件Enable为false时的颜色
        /// </summary>
        public static Color DisabledColor { get; private set; } = Color.Gray;

        public static Color DisabledForeColor { get; private set; } = Color.White;
        ///
        /// 主题改变时触发的事件
        /// 
        public static event EventHandler ThemeChanged;

        private static readonly List<LThemeInterface> list = new List<LThemeInterface>();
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
        public static void SetTheme(LThemeColor theme)
        {
            CurrentTheme = theme;
            PrimaryColor = GetColorByTheme(theme);
            BackColor = FormHelp.AdjustBrightness(PrimaryColor, 0.87F);
            TitleForeColor = FormHelp.GetForeColor(PrimaryColor);
            ForeColor = FormHelp.GetForeColor(BackColor);
            DisabledForeColor = FormHelp.GetForeColor(DisabledColor);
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

        private static Color GetColorByTheme(LThemeColor theme)
        {
            switch (theme)
            {
                case LThemeColor.Red: return Color.FromArgb(244, 67, 54);
                case LThemeColor.Orange: return Color.FromArgb(255, 152, 0);
                case LThemeColor.Yellow: return Color.FromArgb(234, 178, 8);
                case LThemeColor.Green: return Color.FromArgb(76, 175, 80);
                case LThemeColor.Cyan: return Color.FromArgb(0, 188, 212);
                case LThemeColor.Purple: return Color.FromArgb(156, 39, 176);
                case LThemeColor.Black: return Color.FromArgb(33, 33, 33);
                case LThemeColor.White: return Color.FromArgb(240, 240, 240);
                case LThemeColor.Blue:
                default: return Color.FromArgb(30, 136, 229);
            }
        }
    }
}