using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel;
using LunHuiUI.LForms;
using LunHuiUI.LEventArgs;
using LunHuiUI.LThemes;
using LunHuiUI.LControlsBase;
using LunHuiUI.LHelps;

namespace LunHuiUI.LControls
{
    [DesignerCategory("Code")]
    public class LModalOverlay : LControl
    {
        private readonly LForm _ownerForm;
        private bool _isClosed;
        private bool _hasFallbackToNativeMsgBox;
        private Timer _animationTimer;
        private float _cardY;
        private float _startY;
        private float _endY;
        private int _animationFrame;
        private const int AnimationTotalFrames = 18;
        private const int ShadowMargin = 20;
        private const int MinOverlayHeight = 180;
        private const int MinOverlayWidth = 300;

        public int CardWidth { get; set; } = 430;
        public int CardHeight { get; set; } = 250;

        private int cardRadius = 18;
        public int CardRadius
        {
            get => cardRadius; set
            {
                cardRadius = value;
                RebuildShadowCache();
                Invalidate();
            }
        }
        public string Title { get; set; }
        public string Message { get; set; }
        public MessageBoxButtons Buttons { get; set; } = MessageBoxButtons.OKCancel;
        private Rectangle _closeBtnRect;
        private bool _closeBtnHover;
        private string _txtPrimary;
        private string _txtSecondary;
        private DialogResult _drPrimary;
        private DialogResult _drSecondary;
        private Rectangle _rectPrimaryBtn;
        private Rectangle _rectSecondaryBtn;
        private bool _hoverPrimary;
        private bool _hoverSecondary;
        private TaskCompletionSource<DialogResult> _tcs;

        #region 滚动条相关状态
        private float _scrollY = 0;
        private float _scrollContentHeight = 0;
        private float _scrollViewHeight = 0;
        private bool _showScrollbar = false;
        private RectangleF _scrollBarTrackRect;
        private RectangleF _scrollThumbRect;
        private bool _isDraggingThumb = false;
        private float _dragStartY = 0;
        private float _dragStartScrollY = 0;
        #endregion
        private Bitmap _shadowCache;

        private void RebuildShadowCache()
        {
            _shadowCache?.Dispose();
            _shadowCache = null;

            if (CardWidth <= 0 || CardHeight <= 0)
                return;

            _shadowCache = LShadowHelp.BuildShadowBitmap(
                new Rectangle(GetCardRect().X - ShadowMargin, GetCardRect().Y-ShadowMargin, GetCardRect().Width + ShadowMargin * 2, GetCardRect().Height + ShadowMargin * 2),
                CardRadius,
                ShadowMargin,
                Color.FromArgb(7, 0, 0, 0));
        }
        public override int CornerRadius
        {
            get => base.CornerRadius; set
            {
                base.CornerRadius = value;
                RebuildShadowCache();
                Invalidate();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RebuildShadowCache();
            Invalidate();
        }

        private LModalOverlay(LForm owner, string title, string message, MessageBoxButtons buttons)
        {
            _ownerForm = owner;
            this.UseCustomTheme = false;
            Buttons = buttons;
            Title = title;
            Message = message;
            Dock = DockStyle.None;
            Anchor = AnchorStyles.None;
            Cursor = Cursors.Default;

            _isClosed = false;
            _hasFallbackToNativeMsgBox = false;
            SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.Selectable,
                true);
            BuildButtons();
            InitAnimation();
            _ownerForm.SuspendLayout();
            _ownerForm.Controls.Add(this);
            BringToFront();
            _ownerForm.ResumeLayout(false);
            _ownerForm.SizeChanged += Owner_SizeChanged;
            UpdateOverlayBounds();
            BringToFront();
        }

        private void Owner_SizeChanged(object sender, EventArgs e)
        {
            if (IsDisposed || _isClosed || _ownerForm.IsDisposed || _hasFallbackToNativeMsgBox)
                return;

            Rectangle overlayRect = UpdateOverlayBounds();
            BringToFront();

            if (_animationFrame >= AnimationTotalFrames)
            {
                if (overlayRect.Height < MinOverlayHeight || overlayRect.Width < MinOverlayWidth)
                {
                    _hasFallbackToNativeMsgBox = true;
                    DialogResult nativeResult = LMessageBox.Show(Message, Title, Buttons);
                    _isClosed = true;
                    _tcs?.TrySetResult(nativeResult);
                    Visible = false;
                    _animationTimer?.Stop();
                    if (_ownerForm != null && !_ownerForm.IsDisposed)
                    {
                        _ownerForm.SizeChanged -= Owner_SizeChanged;
                        if (_ownerForm.Controls.Contains(this))
                            _ownerForm.Controls.Remove(this);
                    }
                    _animationTimer?.Dispose();
                    Dispose();
                    return;
                }

                float newEndY = (overlayRect.Height - CardHeight) / 2f;
                float minY = ShadowMargin;
                float maxY = overlayRect.Height - CardHeight - ShadowMargin;
                newEndY = Math.Max(minY, Math.Min(newEndY, maxY));
                _cardY = newEndY;
                _endY = newEndY;
            }

            if (overlayRect.Height >= MinOverlayHeight && overlayRect.Width >= MinOverlayWidth)
            {
                LayoutControls();
                Invalidate();
            }
        }

        private Rectangle UpdateOverlayBounds()
        {
            int bw = _ownerForm.BorderWidth;
            int titleH = _ownerForm.TitleHeight;
            Rectangle cr = _ownerForm.ClientRectangle;
            Rectangle rect = new Rectangle(
                bw,
                titleH,
                Math.Max(0, cr.Width - bw * 2),
                Math.Max(0, cr.Height - titleH - bw)
            );
            this.Bounds = rect;
            return rect;
        }

        public static Task<DialogResult> ShowAsync(LForm owner, string message, string title, MessageBoxButtons buttons)
        {
            if (owner == null) throw new ArgumentNullException(nameof(owner));
            var overlay = new LModalOverlay(owner, title, message, buttons);
            overlay._tcs = new TaskCompletionSource<DialogResult>();
            overlay.Focus();
            overlay.StartDropAnimation();
            return overlay._tcs.Task;
        }

        private void BuildButtons()
        {
            switch (Buttons)
            {
                case MessageBoxButtons.OK:
                    _txtPrimary = "确定"; _drPrimary = DialogResult.OK;
                    _txtSecondary = null; _drSecondary = DialogResult.None;
                    break;
                case MessageBoxButtons.YesNo:
                    _txtPrimary = "是"; _drPrimary = DialogResult.Yes;
                    _txtSecondary = "否"; _drSecondary = DialogResult.No;
                    break;
                default:
                    _txtPrimary = "确定"; _drPrimary = DialogResult.OK;
                    _txtSecondary = "取消"; _drSecondary = DialogResult.Cancel;
                    break;
            }
        }

        private void InitAnimation()
        {
            _animationTimer = new Timer { Interval = 20 };
            _animationTimer.Tick += AnimationTimer_Tick;
        }

        public void StartDropAnimation()
        {
            Rectangle overlayRect = UpdateOverlayBounds();

            if (overlayRect.Height < MinOverlayHeight || overlayRect.Width < MinOverlayWidth)
            {
                _hasFallbackToNativeMsgBox = true;
                DialogResult nativeResult = LMessageBox.Show(Message, Title, Buttons);
                _isClosed = true;
                _tcs?.TrySetResult(nativeResult);
                Visible = false;
                if (_ownerForm != null && !_ownerForm.IsDisposed)
                {
                    _ownerForm.SizeChanged -= Owner_SizeChanged;
                    if (_ownerForm.Controls.Contains(this))
                        _ownerForm.Controls.Remove(this);
                }
                Dispose();
                return;
            }

            int formH = overlayRect.Height;
            float minY = ShadowMargin;
            float maxY = formH - CardHeight - ShadowMargin;
            float idealCenterY = (formH - CardHeight) / 2f;

            _endY = Math.Max(minY, Math.Min(idealCenterY, maxY));
            _startY = -CardHeight;
            _cardY = _startY;
            _animationFrame = 0;

            _animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (_isClosed || IsDisposed)
            {
                _animationTimer.Stop();
                return;
            }
            _animationFrame++;
            float t = Clamp((float)_animationFrame / AnimationTotalFrames, 0, 1);
            float eased = 1f - (1f - t) * (1f - t);

            _cardY = _startY + (_endY - _startY) * eased;

            LayoutControls();
            Invalidate();
            if (_animationFrame >= AnimationTotalFrames)
            {
                _animationTimer.Stop();
                LayoutControls();
                Invalidate();
            }
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            if (!_isClosed && !IsDisposed)
                LayoutControls();
        }

        private void LayoutControls()
        {
            var cardRect = GetCardRect();
            int btnH = 32;
            int btnY = cardRect.Bottom - btnH;
            _closeBtnRect = new Rectangle(
                cardRect.Right - 27,
                cardRect.Top + 3,
                27,
                27);
            if (string.IsNullOrEmpty(_txtSecondary))
            {
                _rectPrimaryBtn = new Rectangle(cardRect.Left + 1, btnY, cardRect.Width, btnH);
                _rectSecondaryBtn = Rectangle.Empty;
            }
            else
            {
                int halfW = cardRect.Width / 2;
                _rectSecondaryBtn = new Rectangle(cardRect.Left + 1, btnY - 1, halfW, btnH);
                _rectPrimaryBtn = new Rectangle(cardRect.Left + halfW, btnY - 1, halfW, btnH);
            }
        }

        private Rectangle GetCardRect()
        {
            Size workArea = ClientSize;
            int maxCardW = workArea.Width - ShadowMargin * 2;
            int maxCardH = workArea.Height - ShadowMargin * 2;
            int realCardW = Math.Min(CardWidth, maxCardW);
            int realCardH = Math.Min(CardHeight, maxCardH);
            int x = (workArea.Width - realCardW) / 2;
            int y = (int)Math.Round(_cardY);
            return new Rectangle(x, y, realCardW, realCardH);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_isClosed || IsDisposed || !_showScrollbar) return;

            _scrollY += e.Delta * 0.5f;
            float maxScroll = Math.Max(0, _scrollContentHeight - _scrollViewHeight);
            _scrollY = Math.Max(-maxScroll, Math.Min(0, _scrollY));
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_isClosed || IsDisposed) return;

            if (_isDraggingThumb && _showScrollbar)
            {
                float deltaY = e.Y - _dragStartY;
                float trackHeight = _scrollBarTrackRect.Height - _scrollThumbRect.Height;
                if (trackHeight > 0)
                {
                    float scrollRatio = deltaY / trackHeight;
                    float maxScroll = Math.Max(0, _scrollContentHeight - _scrollViewHeight);
                    _scrollY = _dragStartScrollY - (scrollRatio * maxScroll);
                    _scrollY = Math.Max(-maxScroll, Math.Min(0, _scrollY));
                    Invalidate();
                }
                Cursor = Cursors.Hand;
                return;
            }

            bool oldHoverClose = _closeBtnHover;
            bool oldHoverPri = _hoverPrimary;
            bool oldHoverSec = _hoverSecondary;

            _closeBtnHover = _closeBtnRect.Contains(e.Location);
            _hoverPrimary = _rectPrimaryBtn.Contains(e.Location);
            _hoverSecondary = !_rectSecondaryBtn.IsEmpty && _rectSecondaryBtn.Contains(e.Location);

            if (oldHoverClose != _closeBtnHover || oldHoverPri != _hoverPrimary || oldHoverSec != _hoverSecondary)
            {
                Invalidate();
            }

            if (_showScrollbar && _scrollThumbRect.Contains(e.Location))
            {
                Cursor = Cursors.Hand;
            }
            else
            {
                Cursor = Cursors.Default;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || _isClosed || IsDisposed) return;

            if (_showScrollbar && _scrollThumbRect.Contains(e.Location))
            {
                _isDraggingThumb = true;
                _dragStartY = e.Y;
                _dragStartScrollY = _scrollY;
                return;
            }

            var cardRc = GetCardRect();
            if (_closeBtnRect.Contains(e.Location))
            {
                SetResultAndClose(DialogResult.Cancel);
                return;
            }
            if (_rectPrimaryBtn.Contains(e.Location))
            {
                SetResultAndClose(_drPrimary);
                return;
            }
            if (!_rectSecondaryBtn.IsEmpty && _rectSecondaryBtn.Contains(e.Location))
            {
                SetResultAndClose(_drSecondary);
                return;
            }
            if (!cardRc.Contains(e.Location))
            {
                SetResultAndClose(DialogResult.Cancel);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                _isDraggingThumb = false;
                if (_showScrollbar && _scrollThumbRect.Contains(e.Location))
                {
                    Cursor = Cursors.Hand;
                }
                else
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_isClosed || IsDisposed) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color bgColor = LThemeManager.BackColor;
            Color bdColor = LThemeManager.PrimaryColor;
            g.Clear(bgColor);

            var cardRc = GetCardRect();
            if (cardRc.Width <= 0 || cardRc.Height <= 0)
                return;

            using (var cardPath = RectangleHelp.CreateRoundedRectanglePath(cardRc, CardRadius))
            using (var cardBrush = new SolidBrush(bgColor))
            using (Pen p = new Pen(bdColor, 1))
            {
                Rectangle shadowRect = new Rectangle(cardRc.X - ShadowMargin, cardRc.Y - ShadowMargin, cardRc.Width + ShadowMargin * 2, cardRc.Height + ShadowMargin * 2);
                //DrawShadow(g, shadowRect);
                g.DrawImage(_shadowCache, shadowRect.X,shadowRect.Y);
                g.FillPath(cardBrush, cardPath);
                g.DrawPath(p, cardPath);
            }

            bool isDark = !FormHelp.GetLightTheme(bgColor);
            Color textColor = LThemeManager.ForeColor;
            int titleH = 32;
            int titlePadX = 24;

            using (var foreBrush = new SolidBrush(textColor))
            {
                g.DrawString(Title, _ownerForm.Font, foreBrush, cardRc.Left + titlePadX - 16, cardRc.Top + 6);
            }

            Color lineColor = UseCustomTheme ? Color.FromArgb(100, 100, 100) : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.67F);
            using (var pen = new Pen(lineColor, 1))
            {
                g.DrawLine(pen, cardRc.Left + 1, cardRc.Top + titleH, cardRc.Right - 1, cardRc.Top + titleH);
                g.DrawLine(pen, cardRc.Left + 1, _rectPrimaryBtn.Top, cardRc.Right - 1, _rectPrimaryBtn.Top);
            }

            Color xColor = _closeBtnHover ? Color.FromArgb(220, 80, 80) : textColor;
            using (var pen = new Pen(xColor, 1))
            {
                var r = Rectangle.Inflate(_closeBtnRect, -8, -8);
                g.DrawLine(pen, r.Left, r.Top, r.Right, r.Bottom);
                g.DrawLine(pen, r.Right, r.Top, r.Left, r.Bottom);
            }

            // --- 核心：绘制带滚动条的文本 ---
            int msgTop = cardRc.Top + titleH + 10;
            int paddingX = 16;
            int textWidth = cardRc.Width - paddingX * 2;
            float availableHeight = _rectPrimaryBtn.Top - msgTop - 10;

            // 使用 GenericTypographic 格式精确测量
            SizeF textSize;
            using (var mg = Graphics.FromHwnd(IntPtr.Zero))
            {
                mg.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                using (var sf = new StringFormat(StringFormat.GenericTypographic))
                {
                    sf.Trimming = StringTrimming.Word;

                    int MaxTextHeight = 50000;
                    int MaxTextChars = 20000;
                    if (Message.Length > MaxTextChars)
                        Message = Message.Substring(0, MaxTextChars);

                    textSize = mg.MeasureString(Message, _ownerForm.Font, new SizeF(textWidth, MaxTextHeight), sf);

                }
            }

            _scrollContentHeight = textSize.Height;
            _scrollViewHeight = availableHeight;

            if (_scrollContentHeight > _scrollViewHeight && _scrollViewHeight > 0)
            {
                _showScrollbar = true;
                textWidth -= 10;

                using (var mg = Graphics.FromHwnd(IntPtr.Zero))
                {
                    mg.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    using (var sf = new StringFormat(StringFormat.GenericTypographic))
                    {
                        sf.Trimming = StringTrimming.Word;
                        textSize = mg.MeasureString(Message, _ownerForm.Font, new SizeF(textWidth, int.MaxValue), sf);
                    }
                }
                _scrollContentHeight = textSize.Height;

                float trackWidth = 6;
                float trackX = cardRc.Right - paddingX - trackWidth + 6;
                _scrollBarTrackRect = new RectangleF(trackX, msgTop, trackWidth, availableHeight);

                float thumbHeight = Math.Max(20, (availableHeight / _scrollContentHeight) * availableHeight);
                float maxScroll = Math.Max(0, _scrollContentHeight - _scrollViewHeight);
                float thumbY = msgTop + (maxScroll == 0 ? 0 : (-_scrollY / maxScroll) * (availableHeight - thumbHeight));
                _scrollThumbRect = new RectangleF(trackX, thumbY, trackWidth, thumbHeight);
            }
            else
            {
                _showScrollbar = false;
                _scrollY = 0;
            }

            // 使用 GDI+ 绘制，但坐标强制取整，并使用 GenericTypographic 消除模糊
            if (textWidth > 0 && availableHeight > 0)
            {
                var state = g.Save();
                RectangleF clipRect = new RectangleF(cardRc.Left, msgTop, cardRc.Width, availableHeight);
                g.SetClip(clipRect);

                using (var textBrush = new SolidBrush(textColor))
                {
                    // 强制坐标取整，防止 ClearType 亚像素渲染发虚
                    // 【修复】这里的 cardRc.Left 和 paddingX 都是 int，直接相加，不需要 Math.Round
                    int drawX = cardRc.Left + paddingX;

                    // 【修复】这里 msgTop 是 int，_scrollY 是 float，结果类型为 float。
                    // 强制转为 double 消除 Math.Round 的重载歧义
                    int drawY = (int)Math.Round((double)(msgTop + _scrollY));

                    // 使用 GenericTypographic 消除字体边距，看起来紧凑且锐利
                    using (var sf = new StringFormat(StringFormat.GenericTypographic))
                    {
                        sf.Trimming = StringTrimming.Word;
                        sf.FormatFlags = StringFormatFlags.LineLimit;

                        RectangleF msgRect = new RectangleF(
                            drawX,
                            drawY,
                            textWidth,
                            (int)Math.Ceiling(_scrollContentHeight));

                        g.DrawString(Message, _ownerForm.Font, textBrush, msgRect, sf);
                    }
                }

                g.Restore(state);
            }

            if (_showScrollbar)
            {
                using (var trackBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
                using (var thumbBrush = new SolidBrush(Color.FromArgb(100, 0, 0, 0)))
                using (var trackPath = RectangleHelp.CreateRoundedRectanglePath(Rectangle.Round(_scrollBarTrackRect), 3))
                using (var thumbPath = RectangleHelp.CreateRoundedRectanglePath(Rectangle.Round(_scrollThumbRect), 3))
                {
                    g.FillPath(trackBrush, trackPath);
                    g.FillPath(thumbBrush, thumbPath);
                }
            }

            using (var cardPath = RectangleHelp.CreateRoundedRectanglePath(cardRc, CardRadius))
            {
                g.SetClip(cardPath);
                if (!_rectSecondaryBtn.IsEmpty)
                {
                    DrawHandBtn(g, _rectSecondaryBtn, _txtSecondary, _hoverSecondary, false, isDark);
                }
                DrawHandBtn(g, _rectPrimaryBtn, _txtPrimary, _hoverPrimary, true, isDark);
            }
            g.ResetClip();
        }

        private void DrawHandBtn(Graphics g, Rectangle rect, string text, bool hover, bool isPrimary, bool isDarkBg)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;
            Color back, fore;
            if (isDarkBg)
            {
                back = hover ? FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, -0.75F) : LThemeManager.BackColor;
            }
            else
            {
                Color h = FormHelp.GetLightTheme(LThemeManager.BackColor) ?FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, -0.15F): FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.75F);
                Color nh = LThemeManager.BackColor;
                back = hover ? h : nh;
            }
            fore = FormHelp.GetForeColor(back);
            int r = CardRadius;
            using (var b = new SolidBrush(back))
            using (var btnPath = new GraphicsPath())
                using(var p =new Pen(b))
            {
                if (_rectSecondaryBtn.IsEmpty)
                {
                    btnPath.AddLine(rect.Left, rect.Top, rect.Right, rect.Top);
                    btnPath.AddLine(rect.Right, rect.Top, rect.Right, rect.Bottom - r);
                    btnPath.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                    btnPath.AddLine(rect.Right - r, rect.Bottom, rect.Left + r, rect.Bottom);
                    btnPath.AddArc(rect.Left, rect.Bottom - r, r, r, 90, 90);
                    btnPath.AddLine(rect.Left, rect.Bottom - r, rect.Left, rect.Top);
                }
                else if (!isPrimary)
                {
                    btnPath.AddLine(rect.Left, rect.Top, rect.Right, rect.Top);
                    btnPath.AddLine(rect.Right, rect.Top, rect.Right, rect.Bottom);
                    btnPath.AddLine(rect.Right, rect.Bottom, rect.Left + r, rect.Bottom);
                    btnPath.AddArc(rect.Left, rect.Bottom - r, r, r, 90, 90);
                    btnPath.AddLine(rect.Left, rect.Bottom - r, rect.Left, rect.Top);
                }
                else
                {
                    btnPath.AddLine(rect.Left, rect.Top, rect.Right, rect.Top);
                    btnPath.AddLine(rect.Right, rect.Top, rect.Right, rect.Bottom - r);
                    btnPath.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                    btnPath.AddLine(rect.Right - r, rect.Bottom, rect.Left, rect.Bottom);
                    btnPath.AddLine(rect.Left, rect.Bottom, rect.Left, rect.Top);
                }
                btnPath.CloseAllFigures();
                g.FillPath(b, btnPath);
                g.DrawPath(p, btnPath);
            }
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var tb = new SolidBrush(fore))
            {
                g.DrawString(text, _ownerForm.Font, tb, rect, sf);
            }
        }

        private void SetResultAndClose(DialogResult result)
        {
            if (_isClosed || IsDisposed || _ownerForm.IsDisposed) return;
            _isClosed = true;
            _tcs?.TrySetResult(result);
            Visible = false;
            _animationTimer?.Stop();
            if (_ownerForm != null && !_ownerForm.IsDisposed)
            {
                _ownerForm.SizeChanged -= Owner_SizeChanged;
                if (_ownerForm.Controls.Contains(this))
                    _ownerForm.Controls.Remove(this);
            }
            _animationTimer?.Dispose();
            Dispose();
        }

        private static float Clamp(float val, float min, float max)
        {
            if (val < min) return min;
            if (val > max) return max;
            return val;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_isClosed || IsDisposed)
                return base.ProcessCmdKey(ref msg, keyData);
            if (keyData == Keys.Enter)
            {
                if (!_rectPrimaryBtn.IsEmpty)
                {
                    SetResultAndClose(_drPrimary);
                    return true;
                }
            }
            else if (keyData == Keys.Escape)
            {
                SetResultAndClose(DialogResult.Cancel);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}