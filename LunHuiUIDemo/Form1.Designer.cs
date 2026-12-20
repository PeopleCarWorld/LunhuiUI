using LunHuiUI.LControlsBase;
using System.Windows.Forms;
using LunHuiUI.LControls;
using LunHuiUI.LControls;

namespace LunHuiUIDemo
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new LunHuiUI.LControls.LPanel();
            this.lListBox21 = new LunHuiUI.LControls.LListBox2();
            this.lRadioButton2 = new LunHuiUI.LControls.LRadioButton();
            this.lRadioButton1 = new LunHuiUI.LControls.LRadioButton();
            this.lTitlePanel1 = new LunHuiUI.LControls.LTitlePanel();
            this.lLabel1 = new LunHuiUI.LControls.LLabel();
            this.lRichTextBox1 = new LunHuiUI.LControls.LRichTextBox();
            this.lItemControl_IsGradient2 = new LunHuiUI.LControls.LItemControl();
            this.lLabel2 = new LunHuiUI.LControls.LLabel();
            this.lSlider_IsGradient = new LunHuiUI.LControls.LSlider();
            this.lItemControl_FormText = new LunHuiUI.LControls.LItemControl();
            this.radioButton_OKCancel = new LunHuiUI.LControls.LRadioButton();
            this.radioButton_OK = new LunHuiUI.LControls.LRadioButton();
            this.radioButton_YesNo = new LunHuiUI.LControls.LRadioButton();
            this.lButton_test2 = new LunHuiUI.LControls.LButton();
            this.lButton_test1 = new LunHuiUI.LControls.LButton();
            this.label3 = new LunHuiUI.LControls.LLabel();
            this.textBox_Text = new LunHuiUI.LControls.LTextBox();
            this.label2 = new LunHuiUI.LControls.LLabel();
            this.textBox_Title = new LunHuiUI.LControls.LTextBox();
            this.label1 = new LunHuiUI.LControls.LLabel();
            this.lItemControl_Shadow = new LunHuiUI.LControls.LItemControl();
            this.lItemControl_LeftTitle = new LunHuiUI.LControls.LItemControl();
            this.lItemControl_TitleText = new LunHuiUI.LControls.LItemControl();
            this.lItemControl_IsGradient = new LunHuiUI.LControls.LItemControl();
            this.lItemControl_Icon = new LunHuiUI.LControls.LItemControl();
            this.lItemControl_MaxBt = new LunHuiUI.LControls.LItemControl();
            this.lItemControl_MiniBt = new LunHuiUI.LControls.LItemControl();
            this.lItemControl_MoreBt = new LunHuiUI.LControls.LItemControl();
            this.lItemControl_ControlBox = new LunHuiUI.LControls.LItemControl();
            this.lItemControl_Border = new LunHuiUI.LControls.LItemControl();
            this.panel1.SuspendLayout();
            this.lTitlePanel1.SuspendLayout();
            this.lItemControl_IsGradient2.SuspendLayout();
            this.lItemControl_FormText.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.panel1.Controls.Add(this.lListBox21);
            this.panel1.Controls.Add(this.lRadioButton2);
            this.panel1.Controls.Add(this.lRadioButton1);
            this.panel1.Controls.Add(this.lTitlePanel1);
            this.panel1.Controls.Add(this.lRichTextBox1);
            this.panel1.Controls.Add(this.lItemControl_IsGradient2);
            this.panel1.Controls.Add(this.lItemControl_FormText);
            this.panel1.Controls.Add(this.lItemControl_Shadow);
            this.panel1.Controls.Add(this.lItemControl_LeftTitle);
            this.panel1.Controls.Add(this.lItemControl_TitleText);
            this.panel1.Controls.Add(this.lItemControl_IsGradient);
            this.panel1.Controls.Add(this.lItemControl_Icon);
            this.panel1.Controls.Add(this.lItemControl_MaxBt);
            this.panel1.Controls.Add(this.lItemControl_MiniBt);
            this.panel1.Controls.Add(this.lItemControl_MoreBt);
            this.panel1.Controls.Add(this.lItemControl_ControlBox);
            this.panel1.Controls.Add(this.lItemControl_Border);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(3, 30);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(3);
            this.panel1.ShowBorder = false;
            this.panel1.Size = new System.Drawing.Size(1094, 867);
            this.panel1.TabIndex = 0;
            // 
            // lListBox21
            // 
            this.lListBox21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lListBox21.CornerRadius = 10;
            this.lListBox21.ForeColor = System.Drawing.Color.Black;
            this.lListBox21.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(195)))), ((int)(((byte)(242)))));
            this.lListBox21.ImageList = null;
            this.lListBox21.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.lListBox21.Location = new System.Drawing.Point(532, 630);
            this.lListBox21.Name = "lListBox21";
            this.lListBox21.Padding = new System.Windows.Forms.Padding(5);
            this.lListBox21.SelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.lListBox21.SelectedIndex = -1;
            this.lListBox21.SelectedItem = null;
            this.lListBox21.SelectedValue = null;
            this.lListBox21.SeparatorColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(231)))), ((int)(((byte)(249)))));
            this.lListBox21.Size = new System.Drawing.Size(347, 89);
            this.lListBox21.TabIndex = 17;
            // 
            // lRadioButton2
            // 
            this.lRadioButton2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lRadioButton2.ForeColor = System.Drawing.Color.Black;
            this.lRadioButton2.Location = new System.Drawing.Point(885, 670);
            this.lRadioButton2.Name = "lRadioButton2";
            this.lRadioButton2.Size = new System.Drawing.Size(156, 49);
            this.lRadioButton2.TabIndex = 2;
            this.lRadioButton2.Text = "lRadioButton212121212";
            // 
            // lRadioButton1
            // 
            this.lRadioButton1.AutoSize = true;
            this.lRadioButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lRadioButton1.Checked = true;
            this.lRadioButton1.ForeColor = System.Drawing.Color.Black;
            this.lRadioButton1.Location = new System.Drawing.Point(885, 630);
            this.lRadioButton1.Name = "lRadioButton1";
            this.lRadioButton1.Size = new System.Drawing.Size(156, 31);
            this.lRadioButton1.TabIndex = 1;
            this.lRadioButton1.Text = "lRadioButton1";
            // 
            // lTitlePanel1
            // 
            this.lTitlePanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lTitlePanel1.Controls.Add(this.lLabel1);
            this.lTitlePanel1.CornerRadius = 10;
            this.lTitlePanel1.ForeColor = System.Drawing.Color.White;
            this.lTitlePanel1.Location = new System.Drawing.Point(10, 630);
            this.lTitlePanel1.Name = "lTitlePanel1";
            this.lTitlePanel1.Padding = new System.Windows.Forms.Padding(10, 40, 10, 10);
            this.lTitlePanel1.Size = new System.Drawing.Size(219, 89);
            this.lTitlePanel1.TabIndex = 15;
            this.lTitlePanel1.Text = "lTitlePanel1";
            // 
            // lLabel1
            // 
            this.lLabel1.AutoSize = true;
            this.lLabel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lLabel1.ForeColor = System.Drawing.Color.Black;
            this.lLabel1.Location = new System.Drawing.Point(10, 40);
            this.lLabel1.Name = "lLabel1";
            this.lLabel1.Size = new System.Drawing.Size(69, 23);
            this.lLabel1.TabIndex = 0;
            this.lLabel1.Text = "lLabel1";
            // 
            // lRichTextBox1
            // 
            this.lRichTextBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lRichTextBox1.DetectUrls = true;
            this.lRichTextBox1.FocusBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.lRichTextBox1.ForeColor = System.Drawing.Color.Black;
            this.lRichTextBox1.Location = new System.Drawing.Point(235, 630);
            this.lRichTextBox1.Name = "lRichTextBox1";
            this.lRichTextBox1.Padding = new System.Windows.Forms.Padding(7);
            this.lRichTextBox1.ReadOnly = false;
            this.lRichTextBox1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.lRichTextBox1.SelectionColor = System.Drawing.Color.Black;
            this.lRichTextBox1.Size = new System.Drawing.Size(291, 89);
            this.lRichTextBox1.TabIndex = 13;
            this.lRichTextBox1.Text = "lRichTextBox1";
            this.lRichTextBox1.WaterMarkColor = System.Drawing.Color.Gray;
            this.lRichTextBox1.WaterMarkText = "1234567890测试水印";
            // 
            // lItemControl_IsGradient2
            // 
            this.lItemControl_IsGradient2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_IsGradient2.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_IsGradient2.Controls.Add(this.lLabel2);
            this.lItemControl_IsGradient2.Controls.Add(this.lSlider_IsGradient);
            this.lItemControl_IsGradient2.CornerRadius = 10;
            this.lItemControl_IsGradient2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_IsGradient2.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_IsGradient2.Image = null;
            this.lItemControl_IsGradient2.Location = new System.Drawing.Point(3, 553);
            this.lItemControl_IsGradient2.Name = "lItemControl_IsGradient2";
            this.lItemControl_IsGradient2.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_IsGradient2.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_IsGradient2.TabIndex = 12;
            this.lItemControl_IsGradient2.Text = "窗体渐变程度";
            // 
            // lLabel2
            // 
            this.lLabel2.AutoSize = true;
            this.lLabel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lLabel2.ForeColor = System.Drawing.Color.Black;
            this.lLabel2.Location = new System.Drawing.Point(384, 13);
            this.lLabel2.Name = "lLabel2";
            this.lLabel2.Size = new System.Drawing.Size(53, 23);
            this.lLabel2.TabIndex = 1;
            this.lLabel2.Text = "0.40F";
            // 
            // lSlider_IsGradient
            // 
            this.lSlider_IsGradient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lSlider_IsGradient.CornerRadius = 25;
            this.lSlider_IsGradient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lSlider_IsGradient.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.lSlider_IsGradient.FloatValue = 0.5F;
            this.lSlider_IsGradient.ForeColor = System.Drawing.Color.Black;
            this.lSlider_IsGradient.Location = new System.Drawing.Point(125, 12);
            this.lSlider_IsGradient.Name = "lSlider_IsGradient";
            this.lSlider_IsGradient.Padding = new System.Windows.Forms.Padding(5);
            this.lSlider_IsGradient.Size = new System.Drawing.Size(253, 25);
            this.lSlider_IsGradient.TabIndex = 0;
            this.lSlider_IsGradient.ValueChanged += new System.EventHandler(this.lSlider_IsGradient_ValueChanged);
            // 
            // lItemControl_FormText
            // 
            this.lItemControl_FormText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_FormText.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_FormText.Controls.Add(this.radioButton_OKCancel);
            this.lItemControl_FormText.Controls.Add(this.radioButton_OK);
            this.lItemControl_FormText.Controls.Add(this.radioButton_YesNo);
            this.lItemControl_FormText.Controls.Add(this.lButton_test2);
            this.lItemControl_FormText.Controls.Add(this.lButton_test1);
            this.lItemControl_FormText.Controls.Add(this.label3);
            this.lItemControl_FormText.Controls.Add(this.textBox_Text);
            this.lItemControl_FormText.Controls.Add(this.label2);
            this.lItemControl_FormText.Controls.Add(this.textBox_Title);
            this.lItemControl_FormText.Controls.Add(this.label1);
            this.lItemControl_FormText.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_FormText.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_FormText.Image = null;
            this.lItemControl_FormText.Location = new System.Drawing.Point(3, 503);
            this.lItemControl_FormText.Name = "lItemControl_FormText";
            this.lItemControl_FormText.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_FormText.ShowText = false;
            this.lItemControl_FormText.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_FormText.TabIndex = 11;
            this.lItemControl_FormText.Text = "退出时提示文字（为空时不提示）";
            this.lItemControl_FormText.UseLightBackColor = false;
            // 
            // radioButton_OKCancel
            // 
            this.radioButton_OKCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.radioButton_OKCancel.Dock = System.Windows.Forms.DockStyle.Left;
            this.radioButton_OKCancel.ForeColor = System.Drawing.Color.Black;
            this.radioButton_OKCancel.Location = new System.Drawing.Point(854, 5);
            this.radioButton_OKCancel.Name = "radioButton_OKCancel";
            this.radioButton_OKCancel.ShowBorder = false;
            this.radioButton_OKCancel.Size = new System.Drawing.Size(119, 40);
            this.radioButton_OKCancel.TabIndex = 19;
            this.radioButton_OKCancel.Text = "OKCancel";
            // 
            // radioButton_OK
            // 
            this.radioButton_OK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.radioButton_OK.Dock = System.Windows.Forms.DockStyle.Left;
            this.radioButton_OK.ForeColor = System.Drawing.Color.Black;
            this.radioButton_OK.Location = new System.Drawing.Point(789, 5);
            this.radioButton_OK.Name = "radioButton_OK";
            this.radioButton_OK.ShowBorder = false;
            this.radioButton_OK.Size = new System.Drawing.Size(65, 40);
            this.radioButton_OK.TabIndex = 18;
            this.radioButton_OK.Text = "OK";
            // 
            // radioButton_YesNo
            // 
            this.radioButton_YesNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.radioButton_YesNo.Dock = System.Windows.Forms.DockStyle.Left;
            this.radioButton_YesNo.ForeColor = System.Drawing.Color.Black;
            this.radioButton_YesNo.Location = new System.Drawing.Point(696, 5);
            this.radioButton_YesNo.Name = "radioButton_YesNo";
            this.radioButton_YesNo.ShowBorder = false;
            this.radioButton_YesNo.Size = new System.Drawing.Size(93, 40);
            this.radioButton_YesNo.TabIndex = 17;
            this.radioButton_YesNo.Text = "YesNo";
            // 
            // lButton_test2
            // 
            this.lButton_test2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lButton_test2.CornerRadius = 14;
            this.lButton_test2.Dock = System.Windows.Forms.DockStyle.Left;
            this.lButton_test2.ForeColor = System.Drawing.Color.Black;
            this.lButton_test2.Location = new System.Drawing.Point(602, 5);
            this.lButton_test2.Name = "lButton_test2";
            this.lButton_test2.Size = new System.Drawing.Size(94, 40);
            this.lButton_test2.TabIndex = 16;
            this.lButton_test2.Text = "测试弹窗2";
            this.lButton_test2.UseFlatStyle = true;
            this.lButton_test2.Click += new System.EventHandler(this.lButton_test2_Click);
            // 
            // lButton_test1
            // 
            this.lButton_test1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lButton_test1.CornerRadius = 14;
            this.lButton_test1.Dock = System.Windows.Forms.DockStyle.Left;
            this.lButton_test1.ForeColor = System.Drawing.Color.Black;
            this.lButton_test1.Location = new System.Drawing.Point(508, 5);
            this.lButton_test1.Name = "lButton_test1";
            this.lButton_test1.Size = new System.Drawing.Size(94, 40);
            this.lButton_test1.TabIndex = 3;
            this.lButton_test1.Text = "测试弹窗";
            this.lButton_test1.Click += new System.EventHandler(this.lButton_test1_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.label3.Dock = System.Windows.Forms.DockStyle.Left;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(424, 5);
            this.label3.Name = "label3";
            this.label3.ShowBorder = false;
            this.label3.Size = new System.Drawing.Size(84, 40);
            this.label3.TabIndex = 14;
            this.label3.Text = "按钮样式:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBox_Text
            // 
            this.textBox_Text.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.textBox_Text.Dock = System.Windows.Forms.DockStyle.Left;
            this.textBox_Text.FocusBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.textBox_Text.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.textBox_Text.ForeColor = System.Drawing.Color.Black;
            this.textBox_Text.Location = new System.Drawing.Point(239, 5);
            this.textBox_Text.MaxLength = 32767;
            this.textBox_Text.Multiline = false;
            this.textBox_Text.Name = "textBox_Text";
            this.textBox_Text.Padding = new System.Windows.Forms.Padding(7);
            this.textBox_Text.PasswordChar = '\0';
            this.textBox_Text.Size = new System.Drawing.Size(185, 38);
            this.textBox_Text.TabIndex = 0;
            this.textBox_Text.WaterMarkColor = System.Drawing.Color.Gray;
            this.textBox_Text.WaterMarkText = "";
            this.textBox_Text.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.label2.Dock = System.Windows.Forms.DockStyle.Left;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(155, 5);
            this.label2.Name = "label2";
            this.label2.ShowBorder = false;
            this.label2.Size = new System.Drawing.Size(84, 40);
            this.label2.TabIndex = 12;
            this.label2.Text = "提示文字:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBox_Title
            // 
            this.textBox_Title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.textBox_Title.Dock = System.Windows.Forms.DockStyle.Left;
            this.textBox_Title.FocusBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.textBox_Title.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.textBox_Title.ForeColor = System.Drawing.Color.Black;
            this.textBox_Title.Location = new System.Drawing.Point(55, 5);
            this.textBox_Title.MaxLength = 32767;
            this.textBox_Title.Multiline = false;
            this.textBox_Title.Name = "textBox_Title";
            this.textBox_Title.Padding = new System.Windows.Forms.Padding(7);
            this.textBox_Title.PasswordChar = '\0';
            this.textBox_Title.Size = new System.Drawing.Size(100, 38);
            this.textBox_Title.TabIndex = 10;
            this.textBox_Title.WaterMarkColor = System.Drawing.Color.Gray;
            this.textBox_Title.WaterMarkText = "";
            this.textBox_Title.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(5, 5);
            this.label1.Name = "label1";
            this.label1.ShowBorder = false;
            this.label1.Size = new System.Drawing.Size(50, 40);
            this.label1.TabIndex = 11;
            this.label1.Text = "标题:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lItemControl_Shadow
            // 
            this.lItemControl_Shadow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_Shadow.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_Shadow.CornerRadius = 10;
            this.lItemControl_Shadow.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_Shadow.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_Shadow.Image = null;
            this.lItemControl_Shadow.Location = new System.Drawing.Point(3, 453);
            this.lItemControl_Shadow.Name = "lItemControl_Shadow";
            this.lItemControl_Shadow.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_Shadow.ShowSwitch = true;
            this.lItemControl_Shadow.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_Shadow.TabIndex = 9;
            this.lItemControl_Shadow.Text = "窗体阴影";
            // 
            // lItemControl_LeftTitle
            // 
            this.lItemControl_LeftTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_LeftTitle.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_LeftTitle.CornerRadius = 10;
            this.lItemControl_LeftTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_LeftTitle.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_LeftTitle.Image = null;
            this.lItemControl_LeftTitle.Location = new System.Drawing.Point(3, 403);
            this.lItemControl_LeftTitle.Name = "lItemControl_LeftTitle";
            this.lItemControl_LeftTitle.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_LeftTitle.ShowSwitch = true;
            this.lItemControl_LeftTitle.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_LeftTitle.TabIndex = 10;
            this.lItemControl_LeftTitle.Text = "标题栏位置居左";
            // 
            // lItemControl_TitleText
            // 
            this.lItemControl_TitleText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_TitleText.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_TitleText.CornerRadius = 10;
            this.lItemControl_TitleText.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_TitleText.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_TitleText.Image = null;
            this.lItemControl_TitleText.Location = new System.Drawing.Point(3, 353);
            this.lItemControl_TitleText.Name = "lItemControl_TitleText";
            this.lItemControl_TitleText.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_TitleText.ShowSwitch = true;
            this.lItemControl_TitleText.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_TitleText.TabIndex = 7;
            this.lItemControl_TitleText.Text = "窗体标题文字";
            // 
            // lItemControl_IsGradient
            // 
            this.lItemControl_IsGradient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_IsGradient.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_IsGradient.CornerRadius = 10;
            this.lItemControl_IsGradient.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_IsGradient.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_IsGradient.Image = null;
            this.lItemControl_IsGradient.Location = new System.Drawing.Point(3, 303);
            this.lItemControl_IsGradient.Name = "lItemControl_IsGradient";
            this.lItemControl_IsGradient.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_IsGradient.ShowSwitch = true;
            this.lItemControl_IsGradient.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_IsGradient.TabIndex = 6;
            this.lItemControl_IsGradient.Text = "渐变色标题栏";
            // 
            // lItemControl_Icon
            // 
            this.lItemControl_Icon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_Icon.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_Icon.CornerRadius = 10;
            this.lItemControl_Icon.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_Icon.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_Icon.Image = null;
            this.lItemControl_Icon.Location = new System.Drawing.Point(3, 253);
            this.lItemControl_Icon.Name = "lItemControl_Icon";
            this.lItemControl_Icon.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_Icon.ShowSwitch = true;
            this.lItemControl_Icon.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_Icon.TabIndex = 5;
            this.lItemControl_Icon.Text = "窗体标题图标";
            // 
            // lItemControl_MaxBt
            // 
            this.lItemControl_MaxBt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_MaxBt.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_MaxBt.CornerRadius = 10;
            this.lItemControl_MaxBt.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_MaxBt.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_MaxBt.Image = null;
            this.lItemControl_MaxBt.Location = new System.Drawing.Point(3, 203);
            this.lItemControl_MaxBt.Name = "lItemControl_MaxBt";
            this.lItemControl_MaxBt.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_MaxBt.ShowSwitch = true;
            this.lItemControl_MaxBt.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_MaxBt.TabIndex = 4;
            this.lItemControl_MaxBt.Text = "标题栏最大化按钮";
            // 
            // lItemControl_MiniBt
            // 
            this.lItemControl_MiniBt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_MiniBt.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_MiniBt.CornerRadius = 10;
            this.lItemControl_MiniBt.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_MiniBt.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_MiniBt.Image = null;
            this.lItemControl_MiniBt.Location = new System.Drawing.Point(3, 153);
            this.lItemControl_MiniBt.Name = "lItemControl_MiniBt";
            this.lItemControl_MiniBt.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_MiniBt.ShowSwitch = true;
            this.lItemControl_MiniBt.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_MiniBt.TabIndex = 3;
            this.lItemControl_MiniBt.Text = "标题栏最小化按钮";
            // 
            // lItemControl_MoreBt
            // 
            this.lItemControl_MoreBt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_MoreBt.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_MoreBt.CornerRadius = 10;
            this.lItemControl_MoreBt.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_MoreBt.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_MoreBt.Image = null;
            this.lItemControl_MoreBt.Location = new System.Drawing.Point(3, 103);
            this.lItemControl_MoreBt.Name = "lItemControl_MoreBt";
            this.lItemControl_MoreBt.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_MoreBt.ShowSwitch = true;
            this.lItemControl_MoreBt.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_MoreBt.TabIndex = 2;
            this.lItemControl_MoreBt.Text = "标题栏更多按钮";
            // 
            // lItemControl_ControlBox
            // 
            this.lItemControl_ControlBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_ControlBox.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_ControlBox.CornerRadius = 10;
            this.lItemControl_ControlBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_ControlBox.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_ControlBox.Image = null;
            this.lItemControl_ControlBox.Location = new System.Drawing.Point(3, 53);
            this.lItemControl_ControlBox.Name = "lItemControl_ControlBox";
            this.lItemControl_ControlBox.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_ControlBox.ShowSwitch = true;
            this.lItemControl_ControlBox.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_ControlBox.TabIndex = 1;
            this.lItemControl_ControlBox.Text = "窗体控制按钮";
            // 
            // lItemControl_Border
            // 
            this.lItemControl_Border.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.lItemControl_Border.CardColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.lItemControl_Border.CornerRadius = 10;
            this.lItemControl_Border.Dock = System.Windows.Forms.DockStyle.Top;
            this.lItemControl_Border.ForeColor = System.Drawing.Color.Black;
            this.lItemControl_Border.Image = null;
            this.lItemControl_Border.Location = new System.Drawing.Point(3, 3);
            this.lItemControl_Border.Name = "lItemControl_Border";
            this.lItemControl_Border.Padding = new System.Windows.Forms.Padding(5);
            this.lItemControl_Border.ShowSwitch = true;
            this.lItemControl_Border.Size = new System.Drawing.Size(1088, 50);
            this.lItemControl_Border.TabIndex = 0;
            this.lItemControl_Border.Text = "窗体边框";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1100, 900);
            this.Controls.Add(this.panel1);
            this.ExitString = "确定退出吗？";
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MacOSStyle = true;
            this.MinimumSize = new System.Drawing.Size(400, 300);
            this.Name = "Form1";
            this.Text = "主窗体12345678901234567890";
            this.TitleForeColor = System.Drawing.Color.LawnGreen;
            this.MoreBtClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MoreBtClick);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.SizeChanged += new System.EventHandler(this.Form1_SizeChanged);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.lTitlePanel1.ResumeLayout(false);
            this.lTitlePanel1.PerformLayout();
            this.lItemControl_IsGradient2.ResumeLayout(false);
            this.lItemControl_IsGradient2.PerformLayout();
            this.lItemControl_FormText.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private LItemControl lItemControl_Border;
        private LItemControl lItemControl_ControlBox;
        private  LItemControl lItemControl_MoreBt;
        private LItemControl lItemControl_MiniBt;
        private LItemControl lItemControl_MaxBt;
        private LItemControl lItemControl_Icon;
        private LItemControl lItemControl_IsGradient;
        private LItemControl lItemControl_TitleText;
        private LItemControl lItemControl_Shadow;
        private LItemControl lItemControl_LeftTitle;
        private LPanel panel1;
        private LItemControl lItemControl_FormText;
        private LTextBox textBox_Text;
        private LLabel label2;
        private LLabel label1;
        private LTextBox textBox_Title;
        private LLabel label3;
        private LItemControl lItemControl_IsGradient2;
        private LSlider lSlider_IsGradient;
        private LRichTextBox lRichTextBox1;
        private LTitlePanel lTitlePanel1;
        private LunHuiUI.LControls.LRadioButton lRadioButton1;
        private LunHuiUI.LControls.LRadioButton lRadioButton2;
        private LButton lButton_test1;
        private LButton lButton_test2;
        private LLabel lLabel1;
        private LListBox2 lListBox21;
        private LLabel lLabel2;
        private LunHuiUI.LControls.LRadioButton radioButton_YesNo;
        private LunHuiUI.LControls.LRadioButton radioButton_OK;
        private LunHuiUI.LControls.LRadioButton radioButton_OKCancel;
    }
}