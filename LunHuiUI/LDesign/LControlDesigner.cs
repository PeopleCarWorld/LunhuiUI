using LunHuiUI.LControlsBase;
using System.ComponentModel;
using System.Windows.Forms.Design;

namespace LunHuiUI.LDesign
{
    public class LControlDesigner : ControlDesigner
    {
        // 如果想自己完全接管 SelectionRules，关掉自动判断
        public new bool AutoResizeHandles => false;

        public override SelectionRules SelectionRules
        {
            get
            {
                var ctl = Control as LControl;
                if (ctl != null && ctl.AutoSize)
                {
                    // AutoSize=true：可见 + 可移动，移除所有大小调整标记
                    return SelectionRules.Visible | SelectionRules.Moveable;
                }
                // AutoSize=false：使用原生默认，允许拉伸
                return base.SelectionRules;
            }
        }
    }
}
