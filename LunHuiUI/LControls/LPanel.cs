using LunHuiUI.LEventArgs;
using LunHuiUI.LControlsBase;
using LunHuiUI.LThemes;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LunHuiUI.LControls
{
    /// <summary>
    /// 无法滚动且不带滚动条的LPanel
    /// </summary>
    public partial class LPanel : LContainerControl
    {
        public LPanel()
        {
            this.Padding = new Padding(3, 3, 3, 3);
        }



        #region 重写的属性
        [Browsable(false)]
        public override bool ShowBorder { get => base.ShowBorder; set => base.ShowBorder = value; }

        public override Color BackColor
        {
            get
            {
                return base.BackColor;
            }
            set
            {
                if (value.A < 255) 
                {
                    return;
                }
                base.BackColor = value;
                Invalidate();
            }
        }
        #endregion

    }
}