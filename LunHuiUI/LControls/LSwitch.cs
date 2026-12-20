using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LEventArgs;
using LunHuiUI.LThemes;
using LunHuiUI.LControlsBase;
using LunHuiUI.LHelps;

namespace LunHuiUI.LControls
{
    [DesignerCategory("Code")]
    [DefaultEvent("CheckedChanged")]
    public class LSwitch : LControl
    {
        private bool _checked;
        private readonly int _trackMargin = 2;

        // 动画相关
        private readonly Timer _animTimer;
        private float _animProgress;     // 0 关闭，1 开启
        private bool _targetChecked;      // 动画目标状态

        public LSwitch()
        {
            // 基础尺寸，胶囊开关常用大小
            Size = new Size(55, 30);

            // 动画定时器，间隔15ms
            _animTimer = new Timer();
            _animTimer.Interval = 15;
            _animTimer.Tick += AnimTimer_Tick;

            if (!UseCustomTheme)
            {
                checkTrackColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.5F);
                unCheckTrackColor = LThemeManager.PrimaryColor;
                checkedThumbColor = LThemeManager.PrimaryColor;
                unCheckedThumbColor = BackColor;
            }

            _animProgress = 0f;
            _targetChecked = false;
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            float step = 0.12f;
            float target = _targetChecked ? 1f : 0f;

            if (Math.Abs(_animProgress - target) < 0.001f)
            {
                _animProgress = target;
                _animTimer.Stop();
            }
            else
            {
                // 缓动插值
                if (_animProgress < target)
                    _animProgress = Math.Min(_animProgress + step, target);
                else
                    _animProgress = Math.Max(_animProgress - step, target);
            }
            Invalidate();
        }

        #region 自定义颜色属性
        private Color checkTrackColor = LThemeManager.PrimaryColor;
        [Category("LSwitch外观")]
        [Description("Checked为true时的轨道背景颜色（需开启UseCustomTheme）")]
        [DefaultValue(typeof(Color), "30, 136, 229"), Browsable(true)]
        public Color CheckTrackColor
        {
            get { return checkTrackColor; }
            set
            {
                checkTrackColor = value;
                Invalidate();
            }
        }

        private Color unCheckTrackColor = LThemeManager.BackColor;
        [Category("LSwitch外观")]
        [Description("Checked为false时的轨道背景颜色（需开启UseCustomTheme）")]
        [DefaultValue(typeof(Color), "232,243,252"), Browsable(true)]
        public Color UnCheckTrackColor
        {
            get { return unCheckTrackColor; }
            set
            {
                unCheckTrackColor = value;
                Invalidate();
            }
        }

        private Color checkedThumbColor = Color.White;
        [Category("LSwitch外观")]
        [Description("Checked为true时的滑块颜色（需开启UseCustomTheme）")]
        [DefaultValue(typeof(Color), "255, 255, 255"), Browsable(true)]
        public Color CheckedThumbColor
        {
            get { return checkedThumbColor; }
            set
            {
                checkedThumbColor = value;
                Invalidate();
            }
        }


        private Color unCheckedThumbColor = LThemeManager.PrimaryColor;
        [Category("LSwitch外观")]
        [Description("Checked为false时的滑块颜色（需开启UseCustomTheme）")]
        [DefaultValue(typeof(Color), "30, 136, 229"), Browsable(true)]
        public Color UnCheckedThumbColor
        {
            get { return unCheckedThumbColor; }
            set
            {
                unCheckedThumbColor = value;
                Invalidate();
            }
        }
        #endregion

        [Category("LSwitch外观")]
        [Description("开关是否开启"), DefaultValue(false)]
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                _checked = value;
                _targetChecked = value;
                _animProgress = value ? 1f : 0f;
                OnCheckedChanged(EventArgs.Empty);
                Invalidate();
            }
        }

        private bool useLightBg = false;

        [Category("LSwitch外观")]
        [Description("是否使用亮色背景"), DefaultValue(false)]
        public bool UseLightBg
        {
            get { return useLightBg; }
            set
            {
                useLightBg = value;
                Invalidate();
            }
        }

        [Category("Action")]
        [Description("Checked状态发生变化时触发")]
        public event EventHandler CheckedChanged;
        protected virtual void OnCheckedChanged(EventArgs e)
        {
            CheckedChanged?.Invoke(this, e);
        }

        /// <summary>
        /// 鼠标点击切换开关状态（启动动画）
        /// </summary>
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (!Enabled) return;

            _checked = !_checked;
            OnCheckedChanged(EventArgs.Empty);

            _targetChecked = _checked;
            if (!_animTimer.Enabled)
                _animTimer.Start();
        }

        /// <summary>
        /// 主题变更重绘
        /// </summary>
        public override void OnThemeChanged()
        {
            base.OnThemeChanged();
            if (!UseCustomTheme)
            {
                BackColor = useLightBg ? FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.95F) : LThemeManager.BackColor;
                checkTrackColor = LThemeManager.PrimaryColor;
                unCheckTrackColor = LThemeManager.BackColor;
                checkedThumbColor = LThemeManager.TitleForeColor;
                unCheckedThumbColor = LThemeManager.PrimaryColor;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color bg = UseCustomTheme ? BackColor : (useLightBg ? FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.95f) : LThemeManager.BackColor);
            g.Clear(bg);
            int trackHeight = Height - _trackMargin * 2;
            Rectangle trackRect = new Rectangle(
                _trackMargin,
                _trackMargin,
                Width - _trackMargin * 2,
                trackHeight
            );
            // 根据动画进度插值混合轨道颜色
            Color trackColor;
            Color thumbColor;
            Color bdColor = UseCustomTheme ? BorderColor : LThemeManager.PrimaryColor;
            Color trackOn = UseCustomTheme ? checkTrackColor : LThemeManager.PrimaryColor;
            Color trackOff = UseCustomTheme ? unCheckTrackColor : LThemeManager.BackColor;
            Color thumbOn = UseCustomTheme ? checkedThumbColor : LThemeManager.TitleForeColor;
            Color thumbOff = UseCustomTheme ? unCheckedThumbColor : LThemeManager.PrimaryColor;

            trackColor = Color.FromArgb(
                (int)(trackOff.R * (1 - _animProgress) + trackOn.R * _animProgress),
                (int)(trackOff.G * (1 - _animProgress) + trackOn.G * _animProgress),
                (int)(trackOff.B * (1 - _animProgress) + trackOn.B * _animProgress));

            thumbColor = Color.FromArgb(
                (int)(thumbOff.R * (1 - _animProgress) + thumbOn.R * _animProgress),
                (int)(thumbOff.G * (1 - _animProgress) + thumbOn.G * _animProgress),
                (int)(thumbOff.B * (1 - _animProgress) + thumbOn.B * _animProgress));

            // 禁用状态整体褪色
            if (!Enabled)
            {
                trackColor = FormHelp.AdjustBrightness(trackColor, -0.3f);
                thumbColor = FormHelp.AdjustBrightness(thumbColor, -0.3f);
            }

            // 绘制胶囊轨道
            using (GraphicsPath trackPath = RectangleHelp.CreateRoundedRectanglePath(trackRect, CornerRadius))
            using (SolidBrush trackBrush = new SolidBrush(trackColor))
            using (Pen p = new Pen(bdColor, BorderWidth <= 0 ? 1 : BorderWidth))
            {
                g.FillPath(trackBrush, trackPath);
                if (ShowBorder && BorderWidth > 0) g.DrawPath(p, trackPath);
            }

            // 滑块位置：用动画进度插值
            int thumbSize = trackHeight - 4;
            int thumbY = trackRect.Top + 2;
            float leftX = trackRect.Left + 2;
            float rightX = trackRect.Right - thumbSize - 2;
            int thumbX = (int)(leftX + (rightX - leftX) * _animProgress);

            Rectangle thumbRect = new Rectangle(thumbX, thumbY, thumbSize, thumbSize);
            using (GraphicsPath path = RectangleHelp.CreateRoundedRectanglePath(thumbRect,CornerRadius))
            using (SolidBrush thumbBrush = new SolidBrush(thumbColor))
            using (Pen p = new Pen(thumbBrush, 1))
            {
                g.FillPath(thumbBrush, path);
                g.DrawPath(p, path);
            }
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            // 强制高度固定，防止被拉变形，开关高度固定，宽度允许修改
            height = 30;
            base.SetBoundsCore(x, y, width, height, specified);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer?.Stop();
                _animTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
