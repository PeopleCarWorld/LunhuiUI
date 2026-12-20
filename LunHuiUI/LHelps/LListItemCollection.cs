using System;
using System.Collections;

namespace LunHuiUI.LHelps
{
    public class LListItemCollection : CollectionBase
    {
        /// <summary>
        /// 当集合发生改变（添加、删除、清空、修改）时触发，用于通知 LListBox 刷新界面
        /// </summary>
        public event EventHandler CollectionChanged;

        protected virtual void OnCollectionChanged()
        {
            CollectionChanged?.Invoke(this, EventArgs.Empty);
        }

        // 拦截底层原生的 Insert 动作
        protected override void OnInsert(int index, object value)
        {
            base.OnInsert(index, value);
            OnCollectionChanged();
        }

        // 拦截底层原生的 Remove 动作
        protected override void OnRemove(int index, object value)
        {
            base.OnRemove(index, value);
            OnCollectionChanged();
        }

        // 拦截底层原生的 Clear 动作
        protected override void OnClear()
        {
            base.OnClear();
            OnCollectionChanged();
        }

        // 拦截直接通过索引修改元素的动作 (例如 Items[0] = new LListItem())
        protected override void OnSet(int index, object oldValue, object newValue)
        {
            base.OnSet(index, oldValue, newValue);
            OnCollectionChanged();
        }

        public LListItem this[int index]
        {
            get { return (LListItem)List[index]; }
            set { List[index] = value; } // 这里会自动触发 OnSet
        }

        public int Add(LListItem item)
        {
            return List.Add(item); // 这里会自动触发 OnInsert
        }

        public int Add(string text)
        {
            return List.Add(new LListItem(text)); // 这里会自动触发 OnInsert
        }

        public void Remove(LListItem item)
        {
            List.Remove(item); // 这里会自动触发 OnRemove
        }

        public bool Contains(LListItem item)
        {
            return List.Contains(item);
        }

        public int IndexOf(LListItem item)
        {
            return List.IndexOf(item);
        }

        public void Insert(int index, LListItem item)
        {
            List.Insert(index, item); // 这里会自动触发 OnInsert
        }

        public new int Count => List.Count;
    }
}