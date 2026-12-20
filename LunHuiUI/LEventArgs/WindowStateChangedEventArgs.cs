using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LunHuiUI.LEventArgs
{
    public class WindowStateChangedEventArgs : EventArgs
    {
        public FormWindowState OldState { get; }
        public FormWindowState NewState { get; }

        public WindowStateChangedEventArgs(FormWindowState oldState, FormWindowState newState)
        {
            OldState = oldState;
            NewState = newState;
        }
    }
}
