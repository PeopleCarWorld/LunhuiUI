using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LControlsBase;
using LunHuiUI.LEventArgs;
using LunHuiUI.LThemes;
using LunHuiUI.LHelps;

namespace LunHuiUI.LControls
{
    [DefaultEvent("ValueChanged")]
    public class LVScrollBar : LControl
    {
        private int _minimum = 0;
        private int _maximum = 100;
        private int _value = 0;
        private int _largeChange = 10;

        private bool _isDraggingThumb = false;
        private float _dragStartPos = 0;
        private int _dragStartValue = 0;

        private bool _hoverThumb = false;
        private bool _hoverBtnStart = false;
        private bool _hoverBtnEnd = false;

        private Rectangle _trackRect;
        private Rectangle _thumbRect;
        private Rectangle _btnStartRect;
        private Rectangle _btnEndRect;

        private int ArrowBtnSize => Width;
        private const int TrackThickness = 6;
        private const int FixedThumbHeight = 40; // 固定滑块高度

        public LVScrollBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            UpdateThemeColors();
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            base.SetBoundsCore(x, y, 14, height, specified);
        }

        #region 暴露出来的颜色属性
        private Color _thumbColor = LThemeManager.PrimaryColor;
        [Category("LScrollBar"), Description("滑块颜色")]
        public Color ThumbColor
        {
            get => _thumbColor;
            set { _thumbColor = value; Invalidate(); }
        }

        private Color _arrowColor = LThemeManager.PrimaryColor;
        [Category("LScrollBar"), Description("箭头颜色")]
        public Color ArrowColor
        {
            get => _arrowColor;
            set { _arrowColor = value; Invalidate(); }
        }
        #endregion

        #region 其他属性
        [Category("LScrollBar"), DefaultValue(0)]
        public int Minimum
        {
            get => _minimum;
            set { _minimum = Math.Max(0, value); if (_value < _minimum) Value = _minimum; Invalidate(); }
        }

        [Category("LScrollBar"), DefaultValue(100)]
        public int Maximum
        {
            get => _maximum;
            set { _maximum = Math.Max(_minimum + 1, value); if (_value > _maximum) Value = _maximum; Invalidate(); }
        }

        [Category("LScrollBar"), DefaultValue(0)]
        public int Value
        {
            get => _value;
            set
            {
                int newVal = Math.Max(_minimum, Math.Min(_maximum, value));
                if (_value != newVal)
                {
                    _value = newVal;
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                    Invalidate();
                }
            }
        }

        [Category("LScrollBar"), DefaultValue(10)]
        public int LargeChange
        {
            get => _largeChange;
            set { _largeChange = Math.Max(1, value); Invalidate(); }
        }
        #endregion

        public event EventHandler ValueChanged;

        public override void OnThemeChanged()
        {
            base.OnThemeChanged();
            UpdateThemeColors();
            Invalidate();
        }

        private void UpdateThemeColors()
        {
            if (!UseCustomTheme)
            {
                this.BackColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.70f);
                _thumbColor = LThemeManager.PrimaryColor;
                _arrowColor = LThemeManager.PrimaryColor;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush bgBrush = new SolidBrush(this.BackColor))
            {
                g.FillRectangle(bgBrush, ClientRectangle);
            }

            int btnSize = ArrowBtnSize;
            _btnStartRect = new Rectangle(0, 0, btnSize, btnSize);
            _btnEndRect = new Rectangle(0, Height - btnSize, btnSize, btnSize);

            int trackX = (Width - TrackThickness) / 2;
            _trackRect = new Rectangle(trackX, btnSize, TrackThickness, Height - btnSize * 2);

            float range = _maximum - _minimum;
            if (range <= 0) return;

            // ===== 修改核心：固定滑块大小 =====
            int thumbHeight = FixedThumbHeight;
            // 防止轨道太短滑块溢出
            if (thumbHeight > _trackRect.Height) thumbHeight = _trackRect.Height;

            int scrollableHeight = _trackRect.Height - thumbHeight;
            float posRatio = (float)(_value - _minimum) / range;
            int thumbY = _trackRect.Top + (int)(posRatio * scrollableHeight);

            _thumbRect = new Rectangle(_trackRect.X, thumbY, TrackThickness, thumbHeight);
            // ==================================

            Color thumbDraw = _hoverThumb ? FormHelp.AdjustBrightness(_thumbColor, 0.2f) : _thumbColor;
            using (SolidBrush b = new SolidBrush(thumbDraw))
            using (GraphicsPath p = RectangleHelp.CreateRoundedRectanglePath(_thumbRect, TrackThickness))
            {
                g.FillPath(b, p);
            }

            DrawArrowButton(g, _btnStartRect, _hoverBtnStart, true);
            DrawArrowButton(g, _btnEndRect, _hoverBtnEnd, false);
        }

        private void DrawArrowButton(Graphics g, Rectangle btnRect, bool hover, bool isStart)
        {
            Color currentArrowColor = hover
                ? FormHelp.AdjustBrightness(_arrowColor, 0.2f)
                : _arrowColor;

            PointF p1, p2, p3;
            float cx = btnRect.X + btnRect.Width / 2f;
            float cy = btnRect.Y + btnRect.Height / 2f;

            float arrowWidth = TrackThickness / 2f;
            float arrowHeight = arrowWidth * 1.2f;

            if (isStart)
            {
                p1 = new PointF(cx, cy - arrowHeight);
                p2 = new PointF(cx - arrowWidth, cy + arrowHeight);
                p3 = new PointF(cx + arrowWidth, cy + arrowHeight);
            }
            else
            {
                p1 = new PointF(cx, cy + arrowHeight);
                p2 = new PointF(cx - arrowWidth, cy - arrowHeight);
                p3 = new PointF(cx + arrowWidth, cy - arrowHeight);
            }

            using (var gp = new GraphicsPath())
            using (var arrowBrush = new SolidBrush(currentArrowColor))
            {
                gp.AddPolygon(new[] { p1, p2, p3 });
                g.FillPath(arrowBrush, gp);
            }
        }

        #region 鼠标交互
        private const int WM_MOUSEWHEEL = 0x020A;
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_MOUSEWHEEL)
            {
                int delta = (short)((m.WParam.ToInt64() >> 16) & 0xFFFF);
                if (delta > 0) Value -= LargeChange;
                else if (delta < 0) Value += LargeChange;
                return;
            }
            base.WndProc(ref m);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            if (_thumbRect.Contains(e.Location))
            {
                _isDraggingThumb = true;
                _dragStartValue = _value;
                _dragStartPos = e.Y;
                Capture = true;
                return;
            }

            if (_btnStartRect.Contains(e.Location)) { Value -= LargeChange; return; }
            if (_btnEndRect.Contains(e.Location)) { Value += LargeChange; return; }

            if (_trackRect.Contains(e.Location))
            {
                if (e.Y < _thumbRect.Top) Value -= LargeChange;
                else Value += LargeChange;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_isDraggingThumb)
            {
                float delta = e.Y - _dragStartPos;
                float trackAvail = _trackRect.Height - _thumbRect.Height;
                if (trackAvail > 0)
                {
                    int deltaValue = (int)(delta / trackAvail * (_maximum - _minimum));
                    Value = _dragStartValue + deltaValue;
                }
                return;
            }

            bool oldHoverT = _hoverThumb;
            bool oldHoverS = _hoverBtnStart;
            bool oldHoverE = _hoverBtnEnd;

            Rectangle thumbHit = _thumbRect; thumbHit.Inflate(2, 2);
            _hoverThumb = thumbHit.Contains(e.Location);
            _hoverBtnStart = _btnStartRect.Contains(e.Location);
            _hoverBtnEnd = _btnEndRect.Contains(e.Location);

            Cursor = (_hoverThumb || _hoverBtnStart || _hoverBtnEnd) ? Cursors.Hand : Cursors.Default;

            if (oldHoverT != _hoverThumb || oldHoverS != _hoverBtnStart || oldHoverE != _hoverBtnEnd)
                Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                _isDraggingThumb = false;
                Capture = false;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_isDraggingThumb) return;

            _hoverThumb = false;
            _hoverBtnStart = false;
            _hoverBtnEnd = false;
            Cursor = Cursors.Default;
            Invalidate();
        }
        #endregion
    }
}