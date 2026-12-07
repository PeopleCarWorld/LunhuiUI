using System;
using System.ComponentModel;
using System.Windows.Forms;
using LunHuiUI.LHelps;
using LunHuiUI.LThemes;
using LunHuiUI.LInterfaces;

namespace LunHuiUI.LControlsBase
{
    /// <summary>
    /// 控件的基类
    /// </summary>
    [Designer(typeof(LControlDesigner))]
    [DesignerCategory("Code")]
    public abstract class LControl : Control,LThemeInterface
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
                OnThemeChanged(EventArgs.Empty);
            }
        }

        /// <summary>
        /// 控件的基类
        /// </summary>
        public LControl()
        {
            // 统一开启双缓冲，子类无需重复写
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.Selectable,
                true);

            // 订阅全局主题事件
            ThemeManager.Register(this);
        }


        /// <summary>
        /// 供子类重写的主题变化核心方法
        /// </summary>
        protected virtual void OnThemeChanged(EventArgs e)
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

        //=====关键重写 OnEnabledChanged=====
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (!DesignMode && IsHandleCreated)
            {
                Invalidate();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 注意：这里取消订阅的方法名要和上面订阅的一致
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