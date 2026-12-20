using LunHuiUI.LHelps;
using LunHuiUI.LForms;
using LunHuiUIDemo.Entities;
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
using LunHuiUI.LThemes;
using LunHuiUI.LControls;

namespace LunHuiUIDemo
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
            if (MoremizeBox)
            {
                lItemControl_MoreBt.Checked = true;
            }
            lItemControl_MoreBt.CheckedChanged += LItemControl_MoreBt_CheckedChanged;
            if (MinimizeBox)
            {
                lItemControl_MiniBt.Checked = true;
            }
            lItemControl_MiniBt.CheckedChanged += LItemControl_MiniBt_CheckedChanged;
            if (MaximizeBox)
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
            if (ShowText)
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
            radioButton_OK.Checked = true;
            lItemControl_Shadow.CheckedChanged += LItemControl_Shadow_CheckedChanged;
            LThemeManager.SetTheme(LunHuiUI.LEnums.LThemeColor.Red);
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
                ShowText = true;
            }
            else
            {
                ShowText = false;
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
                MaximizeBox = true;
            }
            else
            {
                MaximizeBox = false;
            }
        }

        private void LItemControl_MiniBt_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                MinimizeBox = true;
            }
            else
            {
                MinimizeBox = false;
            }
        }

        private void LItemControl_MoreBt_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as LItemControl).Checked)
            {
                MoremizeBox = true;
            }
            else
            {
                MoremizeBox = false;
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

            lSlider_IsGradient.MinimumFloat = 0.4f;
            lSlider_IsGradient.MaximumFloat = 0.6f;
            lSlider_IsGradient.FloatValue = 0.5f; // 滑块会跑到正中间（即整数的 50）
            lLabel2.Text = lSlider_IsGradient.FloatValue.ToString("0.000") + "F";
                        
            List<Person> people = new List<Person> {
                new Person { Name = "张三", Age = 20 },
                new Person { Name = "李四", Age = 22 },
                new Person { Name = "王五", Age = 23 },
                new Person { Name = "张六", Age = 24 },
                new Person { Name = "赵七", Age = 25 },
                new Person { Name = "田八", Age = 27 }
            };
            lListBox21.DisplayMember = "Name";
            lListBox21.ValueMember = "Age";
            lListBox21.DataSource = people;
        }



        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            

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

            MessageBoxButtons bb;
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
            else
            {
                bb = MessageBoxButtons.OK;
            }
            //参数说明，第一个为本窗体，第二个为提示文字，第三个为标题，第四个为按钮样式（有YesNO、OK、OKCancel）
            DialogResult res = await LModalOverlay.ShowAsync(form, textBox_Text.Text.Trim(), textBox_Title.Text.Trim(), bb);            
        }

        private void lSlider_IsGradient_ValueChanged(object sender, EventArgs e)
        {
            this.Intensity = lSlider_IsGradient.FloatValue;
            lLabel2.Text = lSlider_IsGradient.FloatValue.ToString("0.000") + "F";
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

            //Form2 ff = new Form2();
            //ff.ShowDialog();
        }

        private void lItemControl1_CheckedChanged(object sender, EventArgs e)
        {
            lButton_test2.Enabled = (sender as LItemControl).Checked;
        }

    }
}
