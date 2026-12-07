using System;
using System.Windows.Forms;

namespace LunHuiUI.LHelps
{
    internal class ReadOnlyControlCollection : Control.ControlCollection
    {
        private readonly bool _isReadOnly;
        public ReadOnlyControlCollection(Control owner, bool isReadOnly) : base(owner)
        {
            _isReadOnly = isReadOnly;
        }

        public override bool IsReadOnly => _isReadOnly;

        public override void Add(Control value)
        {
            if (_isReadOnly)
                throw new NotSupportedException("该控件不支持添加子控件");
            base.Add(value);
        }
        public override void Clear()
        {
            if (_isReadOnly)
                throw new NotSupportedException("该控件不支持添加子控件");
            base.Clear();
        }
        public override void Remove(Control value)
        {
            if (_isReadOnly)
                throw new NotSupportedException("该控件不支持移除子控件");
            base.Remove(value);
        }
    }
}
