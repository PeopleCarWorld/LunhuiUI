using System;

namespace LunHuiUI.LHelps
{
    public class LListItem
    {
        public LListItem()
        {
        }

        public LListItem(string text, object value = null, int imageIndex = -1)
        {
            Text = text;
            Value = value;
            ImageIndex = imageIndex;
        }

        public string Text { get; set; } = string.Empty;
        public object Value { get; set; }
        public int ImageIndex { get; set; } = -1;

        public override string ToString()
        {
            return Text;
        }
    }
}
