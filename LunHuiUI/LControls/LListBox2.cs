using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LunHuiUI.LEventArgs;
using LunHuiUI.LHelps;
using LunHuiUI.LThemes;

namespace LunHuiUI.LControls
{
    /// <summary>
    /// 自定义ListBox控件，封装原生ListBox，支持项图片、自定义Value、鼠标悬浮高亮，完整保留DataSource绑定能力
    /// </summary>
    [LookupBindingProperties("DataSource", "DisplayMember", "ValueMember", "SelectedValue")]
    public class LListBox2 : LPanel
    {
        private readonly ListBox _listBox;
        private int _hoverIndex = -1;
        private ImageList _imageList;

        // 颜色缓存
        private Color _selectedColor = LThemeManager.PrimaryColor;
        private Color _hoverColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.5f);
        private Color _separatorColor = FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.8f);

        public LListBox2()
        {
            // 设置外框边距，防止内部 ListBox 遮挡边框
            this.AutoScroll = false;

            _listBox = new ListBox
            {
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 30,
                IntegralHeight = false,
                SelectionMode = SelectionMode.One,
                Font = this.Font,
                BackColor = this.BackColor,
                ForeColor = this.ForeColor
            };

            // 绘制事件
            _listBox.DrawItem += ListBox_DrawItem;
            _listBox.MeasureItem += ListBox_MeasureItem;

            // 鼠标悬浮
            _listBox.MouseMove += ListBox_MouseMove;
            _listBox.MouseLeave += ListBox_MouseLeave;

            // 事件转发
            _listBox.SelectedIndexChanged += (s, e) => OnSelectedIndexChanged(e);
            _listBox.DataSourceChanged += (s, e) => OnDataSourceChanged(e);
            _listBox.DisplayMemberChanged += (s, e) => OnDisplayMemberChanged(e);
            _listBox.ValueMemberChanged += (s, e) => OnValueMemberChanged(e);
            _listBox.Click += (s, e) => OnClick(e);
            _listBox.DoubleClick += (s, e) => OnDoubleClick(e);

            Controls.Add(_listBox);
        }

        #region 自定义颜色属性
        [Category("LListBox2外观")]
        [Description("选中时的背景颜色，需开启UseCustomTheme")]
        public Color SelectedColor
        {
            get => _selectedColor;
            set { _selectedColor = value; _listBox.Invalidate(); }
        }

        [Category("LListBox2外观")]
        [Description("鼠标悬浮时的背景颜色，需开启UseCustomTheme")]
        public Color HoverColor
        {
            get => _hoverColor;
            set { _hoverColor = value; _listBox.Invalidate(); }
        }

        [Category("LListBox2外观")]
        [Description("底部分割线颜色，需开启UseCustomTheme")]
        public Color SeparatorColor
        {
            get => _separatorColor;
            set { _separatorColor = value; _listBox.Invalidate(); }
        }
        [Browsable(true)]
        public override bool ShowBorder { get => base.ShowBorder; set => base.ShowBorder = value; }
        #endregion

        #region 同步基类颜色
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            if (ShowBorder && BorderWidth > 0) 
            {
                base.DrawBorder(g, ClientRectangle);
            }
        }
        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            if (_listBox != null) _listBox.BackColor = this.BackColor;
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            if (_listBox != null) _listBox.ForeColor = this.ForeColor;
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_listBox != null) _listBox.Font = Font;
        }
        #endregion

        #region 数据集合（完美兼容属性面板设计器）
        [Browsable(true)]
        [Description("图像列表，提供列表项图标图片")]
        public ImageList ImageList
        {
            get { return _imageList; }
            set { _imageList = value; _listBox.Invalidate(); }
        }

        // 【核心修复】：暴露原生集合，并允许设计器序列化它。
        // 这样在属性面板里点开 Items，弹出的就是原生的字符串集合编辑器！
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        [Description("获取列表框中的项集合。")]
        public ListBox.ObjectCollection Items
        {
            get { return _listBox.Items; }
        }
        #endregion

        #region 原生DataSource绑定全套属性
        [Browsable(true), DefaultValue(null)]
        [Editor("System.Windows.Forms.Design.DataSourceListEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        public object DataSource
        {
            get => _listBox.DataSource;
            set => _listBox.DataSource = value;
        }

        [Browsable(true), DefaultValue("")]
        public string DisplayMember
        {
            get => _listBox.DisplayMember;
            set => _listBox.DisplayMember = value;
        }

        [Browsable(true), DefaultValue("")]
        public string ValueMember
        {
            get => _listBox.ValueMember;
            set => _listBox.ValueMember = value;
        }

        [Browsable(false)]
        public object SelectedValue
        {
            get => _listBox.SelectedValue;
            set => _listBox.SelectedValue = value;
        }

        [Browsable(false)]
        public int SelectedIndex
        {
            get => _listBox.SelectedIndex;
            set => _listBox.SelectedIndex = value;
        }

        [Browsable(false)]
        public object SelectedItem
        {
            get => _listBox.SelectedItem;
            set => _listBox.SelectedItem = value;
        }

        [Browsable(true), DefaultValue(SelectionMode.One)]
        public SelectionMode SelectionMode
        {
            get => _listBox.SelectionMode;
            set => _listBox.SelectionMode = value;
        }

        [Browsable(true), DefaultValue(30)]
        public int ItemHeight
        {
            get => _listBox.ItemHeight;
            set => _listBox.ItemHeight = value;
        }

        [Browsable(false)]
        public int Count => _listBox.Items.Count;
        #endregion

        #region 事件
        public event EventHandler SelectedIndexChanged;
        public event EventHandler DataSourceChanged;
        public event EventHandler DisplayMemberChanged;
        public event EventHandler ValueMemberChanged;

        protected virtual void OnSelectedIndexChanged(EventArgs e) => SelectedIndexChanged?.Invoke(this, e);
        protected virtual void OnDataSourceChanged(EventArgs e) => DataSourceChanged?.Invoke(this, e);
        protected virtual void OnDisplayMemberChanged(EventArgs e) => DisplayMemberChanged?.Invoke(this, e);
        protected virtual void OnValueMemberChanged(EventArgs e) => ValueMemberChanged?.Invoke(this, e);
        #endregion

        #region 鼠标悬浮
        private void ListBox_MouseMove(object sender, MouseEventArgs e)
        {
            int hover = _listBox.IndexFromPoint(e.Location);
            if (_hoverIndex != hover)
            {
                _hoverIndex = hover;
                _listBox.Invalidate();
            }
        }
        private void ListBox_MouseLeave(object sender, EventArgs e)
        {
            if (_hoverIndex != -1)
            {
                _hoverIndex = -1;
                _listBox.Invalidate();
            }
        }
        #endregion

        #region 自绘（完美兼容 string 和 LListItem）
        private void ListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _listBox.Items.Count) return;

            Graphics g = e.Graphics;
            //g.SmoothingMode = SmoothingMode.HighQuality;
            Rectangle bounds = e.Bounds;
            bool isSelected = e.State.HasFlag(DrawItemState.Selected);
            bool isHover = e.Index == _hoverIndex;

            Color actualSelectedColor = UseCustomTheme ? _selectedColor : LThemeManager.PrimaryColor;
            Color actualHoverColor = UseCustomTheme ? _hoverColor : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.7f);
            Color actualSeparatorColor = UseCustomTheme ? _separatorColor : FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.8f);
            Color actualDoubleColor = UseCustomTheme ? FormHelp.AdjustBrightness(actualSelectedColor, 0.8f): FormHelp.AdjustBrightness(LThemeManager.PrimaryColor, 0.8f);
            
            Color bgColor = this.BackColor;
            Color textColor;

            if (isSelected)
            {
                bgColor = actualSelectedColor;
            }
            else if (isHover)
            {
                bgColor = actualHoverColor;
            }
            else if (e.Index % 2 == 0)
            {
                bgColor = actualDoubleColor;
            }
            textColor = FormHelp.GetForeColor(bgColor);

            using (SolidBrush bgBrush = new SolidBrush(bgColor))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            int rightPad = _listBox.Items.Count * _listBox.ItemHeight > _listBox.Height ? SystemInformation.VerticalScrollBarWidth : 0;
            object itemObj = _listBox.Items[e.Index];

            // 兼容原生 string 和你自定义的 LListItem
            string itemText = "";
            if (itemObj is LListItem listItem)
            {
                itemText = listItem.Text;
                int leftPad = 10;
                if (_imageList != null && listItem.ImageIndex >= 0 && listItem.ImageIndex < _imageList.Images.Count)
                {
                    var img = _imageList.Images[listItem.ImageIndex];
                    Rectangle imgRect = new Rectangle(bounds.X + leftPad, bounds.Y + (bounds.Height - img.Height) / 2, img.Width, img.Height);
                    g.DrawImage(img, imgRect);
                    leftPad += img.Width + 6;
                }
                TextRenderer.DrawText(g, itemText, e.Font,
                    new Rectangle(bounds.X + leftPad, bounds.Y, bounds.Width - leftPad - 15 - rightPad, bounds.Height),
                    textColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }
            else
            {
                itemText = itemObj?.ToString() ?? "";
                TextRenderer.DrawText(g, itemText, e.Font,
                    new Rectangle(bounds.X + 10, bounds.Y, bounds.Width - 15 - rightPad, bounds.Height),
                    textColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }
        }
        private void ListBox_MeasureItem(object sender, MeasureItemEventArgs e) { }
        #endregion
    }
}