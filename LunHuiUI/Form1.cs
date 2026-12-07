using LunHuiUI.LControls;
using LunHuiUI.LForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LunHuiUI
{
    public partial class Form1 : LForm
    {
        public Form1()
        {
            InitializeComponent();
            if (ShowBorder)
            {
                lItemControl_Border.Checked = true;
            }
            lItemControl_Border.CheckedChanged += LItemControl_Border_CheckedChanged;
            if (ControlBox)
            {
                lItemControl_ControlBox.Checked = true;
            }
            lItemControl_ControlBox.CheckedChanged += LItemControl_ControlBox_CheckedChanged;
            if (ShowMoreBt)
            {
                lItemControl_MoreBt.Checked = true;
            }
            lItemControl_MoreBt.CheckedChanged += LItemControl_MoreBt_CheckedChanged;
            if (ShowMiniBt)
            {
                lItemControl_MiniBt.Checked = true;
            }
            lItemControl_MiniBt.CheckedChanged += LItemControl_MiniBt_CheckedChanged;
            if (ShowMaxBt)
            {
                lItemControl_MaxBt.Checked = true;
            }
            lItemControl_MaxBt.CheckedChanged += LItemControl_MaxBt_CheckedChanged;
            if (ShowIcon)
            {
                lItemControl_Icon.Checked = true;
            }
            lItemControl_Icon.CheckedChanged += LItemControl_Icon_CheckedChanged;
            if (IsGradient)
            {
                lItemControl_IsGradient.Checked = true;
            }
            lItemControl_IsGradient.CheckedChanged += LItemControl_IsGradient_CheckedChanged;
            if (ShowTitle)
            {
                lItemControl_TitleText.Checked = true;
            }
            lItemControl_TitleText.CheckedChanged += LItemControl_TitleText_CheckedChanged;
            if (LeftTitle)
            {
                lItemControl_LeftTitle.Checked = true;
            }
            lItemControl_LeftTitle.CheckedChanged += LItemControl_LeftTitle_CheckedChanged;
            if (ShowShadow)
            {
                lItemControl_Shadow.Checked = true;
            }
            lItemControl_Shadow.CheckedChanged += LItemControl_Shadow_CheckedChanged;
        }
        #region 列表事件
        private void LItemControl_Shadow_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                ShowShadow = true;
            }
            else
            {
                ShowShadow = false;
            }
        }

        private void LItemControl_LeftTitle_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                LeftTitle = true;
            }
            else
            {
                LeftTitle = false;
            }
        }

        private void LItemControl_TitleText_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                ShowTitle = true;
            }
            else
            {
                ShowTitle = false;
            }
        }

        private void LItemControl_IsGradient_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                IsGradient = true;
            }
            else
            {
                IsGradient = false;
            }
        }

        private void LItemControl_Icon_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                ShowIcon = true;
            }
            else
            {
                ShowIcon = false;
            }
        }

        private void LItemControl_MaxBt_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                ShowMaxBt = true;
            }
            else
            {
                ShowMaxBt = false;
            }
        }

        private void LItemControl_MiniBt_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                ShowMiniBt = true;
            }
            else
            {
                ShowMiniBt = false;
            }
        }

        private void LItemControl_MoreBt_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                ShowMoreBt = true;
            }
            else
            {
                ShowMoreBt = false;
            }
        }

        private void LItemControl_ControlBox_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                ControlBox = true;
            }
            else
            {
                ControlBox = false;
            }
        }

        private void LItemControl_Border_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                ShowBorder = true;
            }
            else
            {
                ShowBorder = false;
            }
        }
        #endregion
        private void Form1_Load(object sender, EventArgs e)
        {
            
            textBox_Title.Text = "标题";
            textBox_Text.Text = "测试弹窗";
            textBox_Text.Focus();

            //lSlider_IsGradient.Value = (int)Math.Round((Intensity - 0.4f) / 0.2f * 200);
            //初始化设置：区间为 0.4 到 0.6
            lSlider_IsGradient.MinimumFloat = 0.4f;
            lSlider_IsGradient.MaximumFloat = 0.6f;
            lSlider_IsGradient.FloatValue = 0.5f; // 滑块会跑到正中间（即整数的 50）
            label4.Text = lSlider_IsGradient.FloatValue.ToString("0.000") + "F";

            var rt = lRichTextBox1;
            Console.WriteLine($"rt.Parent = {rt.Parent?.Name}, Type={rt.Parent?.GetType().Name}");
            if (panel1.ContentPanel != null)
            {
                Console.WriteLine($"ContentPanel 子控件数量：{panel1.ContentPanel.Controls.Count}");
                foreach (Control c in panel1.ContentPanel.Controls)
                    Console.WriteLine($" - {c.Name}");
            }
        }



        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            Console.WriteLine(this.Size);

        }


        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Application.Exit();
            Environment.Exit(0);
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r' || e.KeyChar == '\n' && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private async void lButton_test1_Click(object sender, EventArgs e)
        {
            // sender 是button，不能直接传sender，要传父窗体
            LForm form = (sender as Control).FindForm() as LForm;
            if (form == null) return;

            MessageBoxButtons bb = MessageBoxButtons.OKCancel;
            if (radioButton_OK.Checked)
            {
                bb = MessageBoxButtons.OK;
            }
            else if (radioButton_OKCancel.Checked)
            {
                bb = MessageBoxButtons.OKCancel;
            }
            else if (radioButton_YesNo.Checked)
            {
                bb = MessageBoxButtons.YesNo;
            }
            //参数说明，第一个为本窗体，第二个为提示文字，第三个为标题，第四个为按钮样式（有YesNO、OK、OKCancel）
            DialogResult res = await LModalOverlay.ShowAsync(form, textBox_Text.Text.Trim(), textBox_Title.Text.Trim(), bb);            
        }

        private void lSlider_IsGradient_ValueChanged(object sender, EventArgs e)
        {
            Console.WriteLine(lSlider_IsGradient.FloatValue);
            Console.WriteLine(lSlider_IsGradient.Value);
            this.Intensity = lSlider_IsGradient.FloatValue;
            label4.Text = lSlider_IsGradient.FloatValue.ToString("0.000") + "F";
            Console.WriteLine(this.Intensity);
        }

        private void Form1_MoreBtClick(object sender, MouseEventArgs e)
        {
            ThemeForm tf = new ThemeForm();
            tf.ShowDialog();
        }

        private void lButton_test2_Click(object sender, EventArgs e)
        {
            MessageBoxButtons bb = MessageBoxButtons.OKCancel;
            if (radioButton_OK.Checked)
            {
                bb = MessageBoxButtons.OK;
            }
            else if (radioButton_OKCancel.Checked)
            {
                bb = MessageBoxButtons.OKCancel;
            }
            else if (radioButton_YesNo.Checked)
            {
                bb = MessageBoxButtons.YesNo;
            }
            DialogResult dr = LMessageBox.Show(textBox_Text.Text.Trim(), textBox_Title.Text.Trim(), bb,MessageBoxIcon.Error);
            if (dr == DialogResult.OK ||dr == DialogResult.Yes)
            {
                lButton_test1_Click(sender, e);
            }
            lLabel1.Text = dr.ToString()+"                                          123";
        }

        private void lItemControl1_CheckedChanged(object sender, EventArgs e)
        {
            Console.WriteLine((sender as LItemControl).Checked);
        }

    }
}
