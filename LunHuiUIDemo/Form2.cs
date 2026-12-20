using LunHuiUI.LForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LunHuiUIDemo
{
    public partial class Form2 : LForm
    {
        public Form2()
        {
            InitializeComponent();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            lTextBox1.Text = lFlowLayoutPanel21.Width.ToString();
        }

        private void lButton1_Click(object sender, EventArgs e)
        {
            string txt = lTextBox1.Text;
            if (txt.All(char.IsDigit))
            {
                if (int.TryParse(txt, out int numValue))
                {
                    lFlowLayoutPanel21.Width = numValue;
                    Invalidate();
                }
            }
        }
    }
}
