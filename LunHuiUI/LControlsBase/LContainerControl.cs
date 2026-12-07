using System;
using System.ComponentModel;
using System.Windows.Forms;
using LunHuiUI.LInterfaces;
using LunHuiUI.LThemes;

namespace LunHuiUI.LControlsBase
{
    /// <summary>
    /// 容器类控件的基类（支持滚动条、天然支持子控件）
    /// </summary>
    [DesignerCategory("Code")]
    public abstract class LContainerControl : ScrollableControl,LThemeInterface
    {
        private bool _useCustomTheme = false;

        [Category("LunhuiUI")]
        [Description("是否使用自定义主题"), DefaultValue(false)]
        public bool UseCustomTheme
        {
            get => _useCustomTheme;
            set
            {
                if (_useCustomTheme == value) return;
                _useCustomTheme = value;
                // 【优化】：切换开关时，顺便触发一次重绘逻辑，让子类也能同步响应
                OnThemeChanged();
            }
        }

        /// <summary>
        /// 容器控件基类
        /// </summary>
        public LContainerControl()
        {
            // 统一开启双缓冲和自绘优化，防止容器内控件刷新闪烁
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.Selectable |
                ControlStyles.ContainerControl, // 显式声明为容器
                true);
            ThemeManager.Register(this);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 注意：这里取消订阅的方法名要和上面订阅的一致
                //ThemeManager.ThemeChanged -= OnGlobalThemeChanged;
                ThemeManager.Unregister(this);
            }
            base.Dispose(disposing);
        }

        public virtual void OnThemeChanged()
        {
            if (IsHandleCreated && InvokeRequired)
            {
                Invoke(new Action(() => Invalidate()));
                return;
            }
            if (IsHandleCreated)
            {
                Invalidate();
            }
        }
    }
}