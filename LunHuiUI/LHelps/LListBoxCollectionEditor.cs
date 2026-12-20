using System;
using System.ComponentModel.Design;
using System.Windows.Forms.Design;

namespace LunHuiUI.LHelps
{
    public class LListBoxCollectionEditor : CollectionEditor
    {
        public LListBoxCollectionEditor(Type type) : base(type)
        {
        }

        protected override Type[] CreateNewItemTypes()
        {
            // 只允许新建 LListItem，不要放 string
            return new[] { typeof(LListItem) };
        }
    }
}
