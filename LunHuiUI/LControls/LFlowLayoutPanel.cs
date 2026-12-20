using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LunHuiUI.LControlsBase;
using LunHuiUI.LEventArgs;
using LunHuiUI.LInterfaces;
using LunHuiUI.LThemes;
using LunHuiUI.LHelps;

namespace LunHuiUI.LControls
{
    [DesignerCategory("Code")]
    public class LFlowLayoutPanel : Panel, LThemeInterface
    {
        private LVScrollBar _vScrollBar;
        private LHScrollBar _hScrollBar;

        private int _itemSpacing = 5;
        private int _vScrollValue = 0;
        private int _hScrollValue = 0;
        private int _vScrollMax = 0;
        private int _hScrollMax = 0;

        private FlowDirection _flowDirection = FlowDirection.LeftToRight;
        private bool _wrapContents = true;

        private Color _borderColor = Color.Gray;

        #region 公开属性
        [Category("LFlowLayoutPanel2外观"), DefaultValue(FlowDirection.LeftToRight)]
        public FlowDirection FlowDirection
        {
            get => _flowDirection;
            set { _flowDirection = value; PerformLayout(); }
        }

        [Category("LFlowLayoutPanel2外观"), DefaultValue(true)]
        public bool WrapContents
        {
            get => _wrapContents;
            set { _wrapContents = value; PerformLayout(); }
        }

        [Category("LFlowLayoutPanel2外观"), DefaultValue(5)]
        public int ItemSpacing
        {
            get => _itemSpacing;
            set { _itemSpacing = Math.Max(0, value); PerformLayout(); }
        }

        private bool _useCustomTheme = false;

        [Category("LFlowLayoutPanel2外观")]
        [Description("是否启用自定义主题颜色。关闭时跟随全局主题")]
        [DefaultValue(false), Browsable(true)]
        public bool UseCustomTheme
        {
            get { return _useCustomTheme; }
            set
            {
                _useCustomTheme = value;

                if (!_useCustomTheme)
                {
                    BackColor = LThemeManager.BackColor;
                }

                InvalidateNonClientArea();
            }
        }

        [Category("LFlowLayoutPanel2外观")]
        [Description("边框颜色（仅在 BorderStyle 不为 None 时生效）")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; InvalidateNonClientArea(); }
        }
        #endregion

        public LFlowLayoutPanel()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            this.AutoScroll = false;
            this.Padding = new Padding(1);
            this.BackColor = LThemeManager.BackColor;
            this.BorderStyle = BorderStyle.FixedSingle;

            _vScrollBar = new LVScrollBar { Visible = false, Width = 14 };
            _hScrollBar = new LHScrollBar { Visible = false, Height = 14 };
            _vScrollBar.VisibleChanged += _hScrollBar_VisibleChanged;
            _hScrollBar.VisibleChanged += _hScrollBar_VisibleChanged;
            this.Controls.Add(_vScrollBar);
            this.Controls.Add(_hScrollBar);

            _vScrollBar.ValueChanged += (s, e) =>
            {
                _vScrollValue = _vScrollBar.Value;
                UpdateControlPositions();
            };
            _hScrollBar.ValueChanged += (s, e) =>
            {
                _hScrollValue = _hScrollBar.Value;
                UpdateControlPositions();
            };
            if (_useCustomTheme)
            {
                this.BackColor = LThemeManager.BackColor;
                this.ForeColor = LThemeManager.ForeColor;
                this._borderColor = LThemeManager.PrimaryColor;
            }
            SetPadding();
            LThemeManager.Register(this);
        }

        private void _hScrollBar_VisibleChanged(object sender, EventArgs e)
        {
            SetPadding();
        }

        private void SetPadding()
        {
            if (_hScrollBar.Visible == true && _vScrollBar.Visible == false)
            {
                this.Padding = new Padding(3, 3, 15, 3);
            }
            else if (_hScrollBar.Visible == false && _vScrollBar.Visible == true)
            {
                this.Padding = new Padding(3, 3, 3, 15);
            }
            else if (_hScrollBar.Visible == true && _vScrollBar.Visible == true)
            {
                this.Padding = new Padding(3, 3, 15, 15);
            }
            else
            {
                this.Padding = new Padding(3, 3, 3, 3);
            }
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new BorderStyle BorderStyle
        {
            get { return base.BorderStyle; } 
            set
            {
                base.BorderStyle = BorderStyle.FixedSingle; 
            }
        }
        public virtual void OnThemeChanged()
        {
            if (!_useCustomTheme)
            {
                this.BackColor = LThemeManager.BackColor;
                this.ForeColor = LThemeManager.ForeColor;
                this._borderColor = LThemeManager.PrimaryColor;
            }
            InvalidateNonClientArea();
        }
        #region 重绘非客户区
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

        // 相关的重绘标志
        private const uint RDW_INVALIDATE = 0x0001;
        private const uint RDW_FRAME = 0x0400; // 仅重绘非客户区
        private const uint RDW_UPDATENOW = 0x0100; // 立即更新
        private const uint RDW_ERASE = 0x0004;

        /// <summary>
        /// 使窗口框架（非客户区）失效 + 立即更新 + 擦除背景
        /// </summary>
        private void InvalidateNonClientArea()
        {
            if (this.IsHandleCreated)
            {
                // 组合标志：使窗口框架（非客户区）失效 + 立即更新 + 擦除背景
                uint flags = RDW_INVALIDATE | RDW_FRAME | RDW_UPDATENOW | RDW_ERASE;
                RedrawWindow(this.Handle, IntPtr.Zero, IntPtr.Zero, flags);
            }
        }
        #endregion

        // ================= 核心修改区域 =================
        private const int WM_NCPAINT = 0x0085;
        private const int WM_ERASEBKGND = 0x0014;
        protected override void WndProc(ref Message m)
        {
            // 拦截非客户区绘制消息，自己接管边框画法
            if (m.Msg == WM_NCPAINT && BorderStyle != BorderStyle.None)
            {
                // 1. 我们必须自己绘制整个非客户区，否则会出现系统默认线条
                // 使用 GetWindowDC 拿到包含边框的整个窗口设备上下文
                IntPtr hDC = GetWindowDC(m.HWnd);
                if (hDC != IntPtr.Zero)
                {
                    using (Graphics g = Graphics.FromHdc(hDC))
                    {
                        // 获取控件在整个屏幕上的边界，从 (0,0) 开始绘制
                        Rectangle bounds = new Rectangle(0, 0, Width, Height);

                        // 绘制背景色（以防客户区边缘有残留）
                        using (SolidBrush bgBrush = new SolidBrush(this.BackColor))
                        {
                            // 只填充非客户区（最外圈1像素）
                            // 直接填充整个矩形边框区域，然后客户区会覆盖上去，最稳妥
                            g.FillRectangle(bgBrush, 0, 0, Width, 1);                   // Top
                            g.FillRectangle(bgBrush, 0, Height - 1, Width, 1);          // Bottom
                            g.FillRectangle(bgBrush, 0, 1, 1, Height - 2);              // Left
                            g.FillRectangle(bgBrush, Width - 1, 1, 1, Height - 2);      // Right
                        }

                        // 2. 绘制自定义颜色的边框
                        Color drawColor = UseCustomTheme ? _borderColor : LThemeManager.PrimaryColor;
                        using (Pen borderPen = new Pen(drawColor, 1))
                        {
                            // 画在非客户区的绝对边缘
                            g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
                        }
                    }

                    // 释放 DC
                    ReleaseDC(m.HWnd, hDC);
                }

                // 标记消息已处理，阻止系统绘制默认边框
                m.Result = IntPtr.Zero;
                return;
            }

            base.WndProc(ref m);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            SetPadding();
            InvalidateNonClientArea();
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr GetWindowDC(IntPtr hWnd);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        // =================================================

        #region 核心布局算法
        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            RecalcLayout();
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (e.Control != _vScrollBar && e.Control != _hScrollBar)
            {
                RecalcLayout();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                LThemeManager.Unregister(this);
            }
            base.Dispose(disposing);
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            if (e.Control != _vScrollBar && e.Control != _hScrollBar)
            {
                RecalcLayout();
            }
        }

        private void RecalcLayout()
        {
            if (this.IsDisposed || GetNormalControlCount() == 0)
            {
                if (_vScrollBar != null && _hScrollBar != null)
                {
                    _vScrollBar.Visible = false;
                    _hScrollBar.Visible = false;
                }
                return;
            }

            int startX = Padding.Left;
            int startY = Padding.Top;
            int availableWidth = ClientSize.Width - Padding.Horizontal;
            int availableHeight = ClientSize.Height - Padding.Vertical;

            int currentX = startX;
            int currentY = startY;
            int maxUsedX = 0;
            int maxUsedY = 0;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl == _vScrollBar || ctrl == _hScrollBar || !ctrl.Visible) continue;

                int w = ctrl.Width;
                int h = ctrl.Height;

                if (_wrapContents && _flowDirection == FlowDirection.LeftToRight)
                {
                    if (currentX + w > availableWidth && currentX > startX)
                    {
                        currentX = startX;
                        currentY += h + _itemSpacing;
                    }
                }
                else if (_wrapContents && _flowDirection == FlowDirection.TopDown)
                {
                    if (currentY + h > availableHeight && currentY > startY)
                    {
                        currentY = startY;
                        currentX += w + _itemSpacing;
                    }
                }

                maxUsedX = Math.Max(maxUsedX, currentX + w + _itemSpacing);
                maxUsedY = Math.Max(maxUsedY, currentY + h + _itemSpacing);

                if (_flowDirection == FlowDirection.LeftToRight) currentX += w + _itemSpacing;
                else currentY += h + _itemSpacing;
            }

            _vScrollMax = Math.Max(0, maxUsedY + Padding.Bottom - ClientSize.Height);
            _hScrollMax = Math.Max(0, maxUsedX + Padding.Right - ClientSize.Width);

            _vScrollBar.Visible = _vScrollMax > 0;
            _hScrollBar.Visible = _hScrollMax > 0;

            if (_vScrollBar.Visible) availableWidth -= _vScrollBar.Width;
            if (_hScrollBar.Visible) availableHeight -= _hScrollBar.Height;

            if (_vScrollBar.Visible)
            {
                _vScrollBar.Height = ClientSize.Height;
                _vScrollBar.Location = new Point(ClientSize.Width - _vScrollBar.Width, 0);
                _vScrollBar.Maximum = _vScrollMax;
                _vScrollBar.LargeChange = 30;
                _vScrollBar.BringToFront();
            }

            if (_hScrollBar.Visible)
            {
                _hScrollBar.Width = ClientSize.Width - (_vScrollBar.Visible ? _vScrollBar.Width : 0);
                _hScrollBar.Location = new Point(0, ClientSize.Height - _hScrollBar.Height);
                _hScrollBar.Maximum = _hScrollMax;
                _hScrollBar.LargeChange = 30;
                _hScrollBar.BringToFront();
            }

            UpdateControlPositions();
        }

        private void UpdateControlPositions()
        {
            if (this.IsDisposed) return;

            int startX = Padding.Left - _hScrollValue;
            int startY = Padding.Top - _vScrollValue;

            int availableWidth = ClientSize.Width - Padding.Horizontal - (_vScrollBar.Visible ? _vScrollBar.Width : 0);
            int availableHeight = ClientSize.Height - Padding.Vertical - (_hScrollBar.Visible ? _hScrollBar.Height : 0);

            int currentX = startX;
            int currentY = startY;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl == _vScrollBar || ctrl == _hScrollBar || !ctrl.Visible) continue;

                int w = ctrl.Width;
                int h = ctrl.Height;

                if (_wrapContents && _flowDirection == FlowDirection.LeftToRight)
                {
                    if (currentX + w > availableWidth - _hScrollValue + Padding.Left && currentX > startX)
                    {
                        currentX = startX;
                        currentY += h + _itemSpacing;
                    }
                }
                else if (_wrapContents && _flowDirection == FlowDirection.TopDown)
                {
                    if (currentY + h > availableHeight - _vScrollValue + Padding.Top && currentY > startY)
                    {
                        currentY = startY;
                        currentX += w + _itemSpacing;
                    }
                }

                ctrl.Location = new Point(currentX, currentY);

                if (_flowDirection == FlowDirection.LeftToRight) currentX += w + _itemSpacing;
                else currentY += h + _itemSpacing;
            }
        }

        private int GetNormalControlCount()
        {
            int count = 0;
            foreach (Control c in this.Controls)
            {
                if (c != _vScrollBar && c != _hScrollBar) count++;
            }
            return count;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_vScrollBar.Visible)
            {
                _vScrollBar.Value -= e.Delta > 0 ? 40 : -40;
            }
        }
        #endregion
    }
}