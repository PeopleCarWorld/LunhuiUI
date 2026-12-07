using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LunHuiUI.LControls
{
    /// <summary>
    /// 自定义ListBox控件，封装原生ListBox，保持原生API行为一致，支持自绘行
    /// </summary>
    public class LListBox : LPanel
    {
        private readonly ListBox _listBox;

        /// <summary>
        /// 初始化 LListBox 控件
        /// </summary>
        public LListBox()
        {
            _listBox = new ListBox
            {
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 30,
                IntegralHeight = false,
                SelectionMode = SelectionMode.One
            };

            // 内部绘制事件，自己接管绘制逻辑
            _listBox.DrawItem += ListBox_DrawItem;
            _listBox.MeasureItem += ListBox_MeasureItem;

            // 转发事件，全部走virtual OnXXX方法
            _listBox.SelectedIndexChanged += (s, e) => OnSelectedIndexChanged(e);
            _listBox.DataSourceChanged += (s, e) => OnDataSourceChanged(e);
            _listBox.DisplayMemberChanged += (s, e) => OnDisplayMemberChanged(e);
            _listBox.ValueMemberChanged += (s, e) => OnValueMemberChanged(e);

            _listBox.Click += (s, e) => OnClick(e);
            _listBox.DoubleClick += (s, e) => OnDoubleClick(e);

            Controls.Add(_listBox);
        }

        #region 重写同步外观
        /// <summary>
        /// 背景色发生改变，同步到内部ListBox
        /// </summary>
        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            if (_listBox != null) _listBox.BackColor = BackColor;
        }

        /// <summary>
        /// 前景色发生改变，同步到内部ListBox
        /// </summary>
        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            if (_listBox != null) _listBox.ForeColor = ForeColor;
        }

        /// <summary>
        /// 字体发生改变，同步到内部ListBox
        /// </summary>
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_listBox != null) _listBox.Font = Font;
        }
        #endregion

        #region 属性（对齐原生 ListBox）

        /// <summary>
        /// 获取列表框的项集合
        /// </summary>
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("获取列表框中所有项的集合")]
        public ListBox.ObjectCollection Items => _listBox.Items;

        /// <summary>
        /// 获取或设置此列表框的数据源
        /// </summary>
        [Browsable(true)]
        [DefaultValue(null)]
        [Description("获取或设置列表框的数据源，绑定模式下不要直接操作Items集合")]
        public object DataSource
        {
            get => _listBox.DataSource;
            set => _listBox.DataSource = value;
        }

        /// <summary>
        /// 获取或设置显示成员名称，指定数据源中用于显示文本的属性
        /// </summary>
        [Browsable(true)]
        [DefaultValue("")]
        [Description("获取或设置数据源中要显示的属性名称")]
        public string DisplayMember
        {
            get => _listBox.DisplayMember;
            set => _listBox.DisplayMember = value;
        }

        /// <summary>
        /// 获取或设置值成员名称，指定数据源中作为项实际值的属性
        /// </summary>
        [Browsable(true)]
        [DefaultValue("")]
        [Description("获取或设置数据源中作为项实际值的属性名称")]
        public string ValueMember
        {
            get => _listBox.ValueMember;
            set => _listBox.ValueMember = value;
        }

        /// <summary>
        /// 获取或设置选中项的索引，无选中返回‑1
        /// </summary>
        [Browsable(false)]
        [Description("获取或设置当前选中项的索引；无选中返回 -1，运行时有效")]
        public int SelectedIndex
        {
            get => _listBox.SelectedIndex;
            set => _listBox.SelectedIndex = value;
        }

        /// <summary>
        /// 获取或设置选中的项对象
        /// </summary>
        [Browsable(false)]
        [Description("获取或设置当前选中的项对象；无选中返回 null，运行时有效")]
        public object SelectedItem
        {
            get => _listBox.SelectedItem;
            set => _listBox.SelectedItem = value;
        }

        /// <summary>
        /// 获取所有选中项的索引集合，多用于多选模式
        /// </summary>
        [Browsable(false)]
        [Description("获取多选模式下所有选中项的索引集合，运行时有效")]
        public ListBox.SelectedIndexCollection SelectedIndices => _listBox.SelectedIndices;

        /// <summary>
        /// 获取所有选中项对象集合，多用于多选模式
        /// </summary>
        [Browsable(false)]
        [Description("获取多选模式下所有选中项对象集合，运行时有效")]
        public ListBox.SelectedObjectCollection SelectedItems => _listBox.SelectedItems;

        /// <summary>
        /// 获取或设置选择模式（单选、多选简单、多选扩展）
        /// </summary>
        [Browsable(true)]
        [DefaultValue(SelectionMode.One)]
        [Description("设置列表框选择模式：One单选、MultiSimple简单多选、MultiExtended扩展多选")]
        public SelectionMode SelectionMode
        {
            get => _listBox.SelectionMode;
            set => _listBox.SelectionMode = value;
        }

        /// <summary>
        /// 获取或设置是否自动对项进行字母排序
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("是否自动对列表项按字母顺序排序，绑定数据源时该属性无效")]
        public bool Sorted
        {
            get => _listBox.Sorted;
            set => _listBox.Sorted = value;
        }

        /// <summary>
        /// 获取或设置是否启用多列显示
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("是否开启多列模式横向排列列表项")]
        public bool MultiColumn
        {
            get => _listBox.MultiColumn;
            set => _listBox.MultiColumn = value;
        }

        /// <summary>
        /// 获取或设置多列模式下每一列的宽度
        /// </summary>
        [Browsable(true)]
        [DefaultValue(0)]
        [Description("多列模式下每一列的像素宽度")]
        public int ColumnWidth
        {
            get => _listBox.ColumnWidth;
            set => _listBox.ColumnWidth = value;
        }

        /// <summary>
        /// 获取或设置是否强制控件高度对齐行高
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("为true时控件高度强制对齐行高；封装控件建议设置为false，避免布局异常")]
        public bool IntegralHeight
        {
            get => _listBox.IntegralHeight;
            set => _listBox.IntegralHeight = value;
        }

        /// <summary>
        /// 获取或设置最顶部可见项的索引
        /// </summary>
        [Browsable(false)]
        [Description("获取或设置列表最顶部可见项的索引，用于滚动定位，运行时有效")]
        public int TopIndex
        {
            get => _listBox.TopIndex;
            set => _listBox.TopIndex = value;
        }

        /// <summary>
        /// 获取或设置水平滚动逻辑宽度
        /// </summary>
        [Browsable(false)]
        [Description("获取或设置列表内容水平逻辑宽度，控制水平滚动范围，运行时有效")]
        public int HorizontalExtent
        {
            get => _listBox.HorizontalExtent;
            set => _listBox.HorizontalExtent = value;
        }

        /// <summary>
        /// 获取或设置是否显示水平滚动条
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("是否显示水平滚动条")]
        public bool HorizontalScrollbar
        {
            get => _listBox.HorizontalScrollbar;
            set => _listBox.HorizontalScrollbar = value;
        }

        /// <summary>
        /// 获取或设置每一行条目的高度（像素）
        /// </summary>
        [Browsable(true)]
        [DefaultValue(30)]
        [Description("自绘固定模式下每一行条目的像素高度")]
        public int ItemHeight
        {
            get => _listBox.ItemHeight;
            set => _listBox.ItemHeight = value;
        }

        /// <summary>
        /// 获取或设置是否支持Tab制表符
        /// </summary>
        [Browsable(true)]
        [DefaultValue(true)]
        [Description("是否解析列表项文本中的Tab制表符")]
        public bool UseTabStops
        {
            get => _listBox.UseTabStops;
            set => _listBox.UseTabStops = value;
        }

        /// <summary>
        /// 获取或设置滚动条是否始终可见
        /// </summary>
        [Browsable(true)]
        [DefaultValue(false)]
        [Description("内容不足时滚动条是否依然保持可见")]
        public bool ScrollAlwaysVisible
        {
            get => _listBox.ScrollAlwaysVisible;
            set => _listBox.ScrollAlwaysVisible = value;
        }

        /// <summary>
        /// 获取列表项总数量
        /// </summary>
        [Browsable(false)]
        [Description("获取列表中项的总数量，运行时只读")]
        public int Count => _listBox.Items.Count;
        #endregion

        #region 公共方法（和原生签名一致）
        /// <summary>
        /// 开始批量更新，抑制重绘，提升大量添加项性能
        /// </summary>
        [Description("开始批量更新，暂时禁止控件重绘，大量添加项前调用")]
        public void BeginUpdate() => _listBox.BeginUpdate();

        /// <summary>
        /// 结束批量更新，恢复重绘
        /// </summary>
        [Description("结束批量更新，恢复控件重绘，与BeginUpdate成对使用")]
        public void EndUpdate() => _listBox.EndUpdate();

        /// <summary>
        /// 清除所有选中状态
        /// </summary>
        [Description("取消所有项的选中状态")]
        public void ClearSelected() => _listBox.ClearSelected();

        /// <summary>
        /// 设置指定索引项是否选中
        /// </summary>
        /// <param name="index">项索引</param>
        /// <param name="selected">true选中，false取消选中</param>
        [Description("设置指定索引的项为选中或取消选中状态，多用于多选模式")]
        public void SetSelected(int index, bool selected) => _listBox.SetSelected(index, selected);

        /// <summary>
        /// 根据屏幕坐标获取对应的项索引
        /// </summary>
        /// <param name="p">控件内部坐标点</param>
        /// <returns>命中项索引，无命中返回‑1</returns>
        [Description("根据控件内坐标点获取对应的项索引；没有命中项返回‑1")]
        public int IndexFromPoint(Point p) => _listBox.IndexFromPoint(p);

        /// <summary>
        /// 根据x,y坐标获取对应的项索引
        /// </summary>
        /// <param name="x">X坐标</param>
        /// <param name="y">Y坐标</param>
        /// <returns>命中项索引，无命中返回‑1</returns>
        [Description("根据控件内X,Y坐标获取对应项索引；没有命中项返回‑1")]
        public int IndexFromPoint(int x, int y) => _listBox.IndexFromPoint(x, y);

        /// <summary>
        /// 获取项要显示的文本，会自动处理DisplayMember绑定
        /// </summary>
        /// <param name="item">列表项对象</param>
        /// <returns>显示的字符串</returns>
        [Description("获取项的显示文本，会自动处理DisplayMember数据绑定")]
        public string GetItemText(object item) => _listBox.GetItemText(item);
        #endregion

        #region 受保护虚方法 OnXXX
        /// <summary>
        /// 触发SelectedIndexChanged事件；子类可重写该方法拦截选中变更
        /// </summary>
        /// <param name="e">事件参数</param>
        protected virtual void OnSelectedIndexChanged(EventArgs e)
        {
            SelectedIndexChanged?.Invoke(this, e);
        }

        /// <summary>
        /// 触发DataSourceChanged事件；子类可重写该方法拦截数据源变更
        /// </summary>
        /// <param name="e">事件参数</param>
        protected virtual void OnDataSourceChanged(EventArgs e)
        {
            DataSourceChanged?.Invoke(this, e);
        }

        /// <summary>
        /// 触发DisplayMemberChanged事件；子类可重写该方法拦截DisplayMember变更
        /// </summary>
        /// <param name="e">事件参数</param>
        protected virtual void OnDisplayMemberChanged(EventArgs e)
        {
            DisplayMemberChanged?.Invoke(this, e);
        }

        /// <summary>
        /// 触发ValueMemberChanged事件；子类可重写该方法拦截ValueMember变更
        /// </summary>
        /// <param name="e">事件参数</param>
        protected virtual void OnValueMemberChanged(EventArgs e)
        {
            ValueMemberChanged?.Invoke(this, e);
        }
        #endregion

        #region 事件定义
        /// <summary>
        /// 当前选中索引发生改变时触发
        /// </summary>
        [Description("列表选中项索引发生变化时触发")]
        public event EventHandler SelectedIndexChanged;

        /// <summary>
        /// 数据源DataSource变更时触发
        /// </summary>
        [Description("DataSource数据源发生改变时触发")]
        public event EventHandler DataSourceChanged;

        /// <summary>
        /// DisplayMember属性变更时触发
        /// </summary>
        [Description("DisplayMember属性发生改变时触发")]
        public event EventHandler DisplayMemberChanged;

        /// <summary>
        /// ValueMember属性变更时触发
        /// </summary>
        [Description("ValueMember属性发生改变时触发")]
        public event EventHandler ValueMemberChanged;
        #endregion

        #region 内部绘制
        /// <summary>
        /// 内部DrawItem绘制回调，实现自绘行
        /// </summary>
        private void ListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _listBox.Items.Count) return;

            e.DrawBackground();
            e.DrawFocusRectangle();

            string text = _listBox.GetItemText(_listBox.Items[e.Index]);
            using (var brush = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(text, e.Font, brush, e.Bounds.X, e.Bounds.Y);
            }
        }

        /// <summary>
        /// MeasureItem预留，OwnerDrawVariable可变行高模式才会触发
        /// </summary>
        private void ListBox_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            // 固定行高 OwnerDrawFixed 模式不会执行，可变行高时在此设置 e.ItemHeight
        }
        #endregion
    }
}
