using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using LunHuiUI.LControls;

namespace LunHuiUI.LHelps
{
    public class LControlDesigner : ControlDesigner
    {
        public override SelectionRules SelectionRules
        {
            get
            {
                if (Control is LLabel lbl && lbl.AutoSizing)
                {
                    return SelectionRules.Moveable | SelectionRules.Visible;
                }
                return base.SelectionRules;
            }
        }
    }
}
