using LunHuiUI.LControls;
using LunHuiUI.LHelps;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LunHuiUI.LForms
{
    public partial class LMessageBox : LForm
    {
        private LPanel lPanel_main;
        private LButton lButton_Cancel;
        private LButton lButton_Ok;
        private LLabel lLabel1;
        private LPanel lPanel_Bottom;
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lPanel_Bottom = new LunHuiUI.LControls.LPanel();
            this.lButton_Ok = new LunHuiUI.LControls.LButton();
            this.lButton_Cancel = new LunHuiUI.LControls.LButton();
            this.lPanel_main = new LunHuiUI.LControls.LPanel();
            this.lLabel1 = new LunHuiUI.LControls.LLabel();
            this.lPanel_Bottom.SuspendLayout();
            this.lPanel_main.SuspendLayout();
            this.SuspendLayout();
            // 
            // lPanel_Bottom
            // 
            this.lPanel_Bottom.Controls.Add(this.lButton_Ok);
            this.lPanel_Bottom.Controls.Add(this.lButton_Cancel);
            this.lPanel_Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lPanel_Bottom.ForeColor = System.Drawing.Color.Black;
            this.lPanel_Bottom.Location = new System.Drawing.Point(3, 257);
            this.lPanel_Bottom.Name = "lPanel_Bottom";
            this.lPanel_Bottom.Padding = new System.Windows.Forms.Padding(3);
            this.lPanel_Bottom.Size = new System.Drawing.Size(394, 40);
            this.lPanel_Bottom.TabIndex = 0;
            // 
            // lButton_Ok
            // 
            this.lButton_Ok.CornerRadius = 10;
            this.lButton_Ok.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lButton_Ok.ForeColor = System.Drawing.Color.White;
            this.lButton_Ok.Location = new System.Drawing.Point(5, 5);
            this.lButton_Ok.Name = "lButton_Ok";
            this.lButton_Ok.Size = new System.Drawing.Size(197, 35);
            this.lButton_Ok.TabIndex = 1;
            this.lButton_Ok.Text = "lButton_Ok";
            // 
            // lButton_Cancel
            // 
            this.lButton_Cancel.CornerRadius = 10;
            this.lButton_Cancel.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lButton_Cancel.ForeColor = System.Drawing.Color.White;
            this.lButton_Cancel.Location = new System.Drawing.Point(202, 5);
            this.lButton_Cancel.Name = "lButton_Cancel";
            this.lButton_Cancel.Size = new System.Drawing.Size(187, 35);
            this.lButton_Cancel.TabIndex = 0;
            this.lButton_Cancel.Text = "lButton_Cancel";
            // 
            // lPanel_main
            // 
            this.lPanel_main.Controls.Add(this.lLabel1);
            this.lPanel_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lPanel_main.ForeColor = System.Drawing.Color.Black;
            this.lPanel_main.Location = new System.Drawing.Point(3, 30);
            this.lPanel_main.Name = "lPanel_main";
            this.lPanel_main.Padding = new System.Windows.Forms.Padding(5);
            this.lPanel_main.Size = new System.Drawing.Size(394, 227);
            this.lPanel_main.TabIndex = 1;
            // 
            // lLabel1
            // 
            this.lLabel1.AutoSize = true;
            this.lLabel1.ForeColor = System.Drawing.Color.Black;
            this.lLabel1.Location = new System.Drawing.Point(5, 5);
            this.lLabel1.Name = "lLabel1";
            this.lLabel1.ShowBorder = false;
            this.lLabel1.Size = new System.Drawing.Size(69, 23);
            this.lLabel1.TabIndex = 0;
            this.lLabel1.Text = "lLabel1";
            // 
            // LMessageBox
            // 
            this.AllowResize = false;
            this.AnimMs = 100;
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.lPanel_main);
            this.Controls.Add(this.lPanel_Bottom);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(400, 270);
            this.MoremizeBox = false;
            this.Name = "LMessageBox";
            this.ShowInTaskbar = false;
            this.Text = "LMessageBox";
            this.CloseButtonClick += new System.Windows.Forms.MouseEventHandler(this.LMessageBox_CloseButtonClick);
            this.lPanel_Bottom.ResumeLayout(false);
            this.lPanel_main.ResumeLayout(false);
            this.lPanel_main.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        /// <summary>
        /// 提示弹窗
        /// </summary>
        private LMessageBox(string text, string caption, MessageBoxButtons buttons,MessageBoxIcon icon = MessageBoxIcon.None)
        {
            InitializeComponent();
            switch (icon)
            {
                case MessageBoxIcon.Error:
                    this.Icon = Properties.Resources.Error;
                    this.ShowIcon = true;
                    break;
                case MessageBoxIcon.Warning:
                    this.Icon = Properties.Resources.Warning;
                    break;
                case MessageBoxIcon.Information:
                    this.Icon = Properties.Resources.Information;
                    break;
                case MessageBoxIcon.Question:
                    this.Icon = Properties.Resources.Question;
                    break;
                case MessageBoxIcon.None:
                default:
                    this.ShowIcon = false;
                    break;
            }
            this.Text = caption;
            this.lLabel1.Text = text;

            // ================= 自适应尺寸核心逻辑 =================

            // 1. 测量纯文本单行宽度，计算理想宽度
            Size textSize = TextRenderer.MeasureText(text, this.lLabel1.Font);

            int minWidth = 300;
            int maxWidth = Screen.PrimaryScreen.WorkingArea.Width * 6 / 10;

            // 目标窗口宽度 = 文本宽度 + 各种边框和边距余量
            int targetWidth = textSize.Width + 60;
            targetWidth = Math.Max(minWidth, Math.Min(targetWidth, maxWidth));

            // 2. 先确定窗口宽度，让内部 Panel 跟着变宽
            this.ClientSize = new Size(targetWidth, this.ClientSize.Height);

            // 3. 计算 LLabel1 的边距。使用 lPanel_main 的 Padding 来彻底限制文字不覆盖边框
            int margin = lPanel_main.CornerRadius + lPanel_main.BorderWidth + 5;
            this.lPanel_main.Padding = new Padding(margin, margin, margin, margin);

            // 移除 Dock，恢复 AutoSizing，以便 LLabel 能准确测量多行文本的高度
            this.lLabel1.Dock = DockStyle.None;
            this.lLabel1.Location = new Point(margin, margin);

            // 计算 Panel 内部真正可用的宽度
            int maxAvailableWidth = lPanel_main.Width - (margin * 2) - (lPanel_main.BorderWidth * 2);
            this.lLabel1.MaximumSize = new Size(maxAvailableWidth, 99999);

            // 4. 获取换行后的真实所需高度
            Size labelSize = this.lLabel1.GetPreferredSize(this.lLabel1.MaximumSize);

            // 强制把宽度撑满，高度设为计算出来的高度
            this.lLabel1.Size = new Size(maxAvailableWidth, labelSize.Height);
            this.lLabel1.Location = new Point(5, 5);
            // 5. 计算整个窗体的目标高度
            int panelMainHeight = labelSize.Height + margin * 2;
            int targetHeight = panelMainHeight + lPanel_Bottom.Height;

            // 限制最大高度为屏幕的 80%
            int maxHeight = Screen.PrimaryScreen.WorkingArea.Height * 8 / 10;
            if (targetHeight > maxHeight)
            {
                targetHeight = maxHeight;
                // 超过最大高度时，开启面板滚动条
                lPanel_main.AutoScroll = true;
            }
            else
            {
                lPanel_main.AutoScroll = false;
            }

            // 6. 最终应用高度
            this.ClientSize = new Size(this.ClientSize.Width, targetHeight);

            // ====================================================

            buildButton(buttons);
        }

        private void buildButton(MessageBoxButtons buttons)
        {
            // 清除可能存在的 Dock 状态
            lButton_Ok.Dock = DockStyle.None;
            lButton_Cancel.Dock = DockStyle.None;

            int panelPadding = lPanel_Bottom.Padding.Left; // 左右边缘的间距
            //lPanel_Bottom.Padding = new Padding(panelPadding, panelPadding, panelPadding, panelPadding);

            // 可用宽度 = 面板总宽 - 左右内边距
            int availableWidth = lPanel_Bottom.ClientRectangle.Width - lPanel_Bottom.Padding.Horizontal;
            switch (buttons)
            {
                
                case MessageBoxButtons.OKCancel:
                    lButton_Ok.Text = "确认";
                    lButton_Cancel.Text = "取消";
                    lButton_Ok.Visible = true;
                    lButton_Cancel.Visible = true;

                    // 平分宽度：计算中间也留出 panelPadding 的间隔
                    int btnWidth = availableWidth / 2;
                    int btnHeight = lPanel_Bottom.Height - panelPadding * 2;
                    int btnY = panelPadding;

                    // 设置左右两个按钮的位置
                    lButton_Cancel.SetBounds(panelPadding, btnY, btnWidth, btnHeight);
                    lButton_Ok.SetBounds(panelPadding + btnWidth + panelPadding, btnY, btnWidth, btnHeight);
                    lButton_Ok.Dock = DockStyle.Left;
                    lButton_Cancel.Dock = DockStyle.Right;
                    break;
                case MessageBoxButtons.YesNo:
                    lButton_Ok.Text = "是";
                    lButton_Cancel.Text = "否";
                    lButton_Ok.Visible = true;
                    lButton_Cancel.Visible = true;

                    // 平分宽度
                    int btnWidth2 = availableWidth / 2;
                    int btnHeight2 = lPanel_Bottom.Height - panelPadding * 2;
                    int btnY2 = panelPadding;

                    lButton_Cancel.SetBounds(panelPadding, btnY2, btnWidth2, lButton_Cancel.Height);
                    lButton_Ok.SetBounds(panelPadding + btnWidth2 + panelPadding, btnY2, btnWidth2, lButton_Ok.Height);

                    lButton_Ok.Dock = DockStyle.Left;
                    lButton_Cancel.Dock = DockStyle.Right;
                    break;
                case MessageBoxButtons.OK:
                default:
                    lButton_Ok.Text = "确认";
                    lButton_Ok.Visible = true;
                    lButton_Cancel.Visible = false;

                    // 单个按钮：直接 Fill 填满可用区域，自然就居中了
                    lButton_Ok.Dock = DockStyle.Fill;
                    break;
            }

            // 绑定事件（先解绑，防止重复绑定）
            lButton_Ok.Click -= LButton_Ok_Click;
            lButton_Cancel.Click -= LButton_Cancel_Click;
            lButton_Ok.Click += LButton_Ok_Click;
            lButton_Cancel.Click += LButton_Cancel_Click;
        }

        private void LButton_Cancel_Click(object sender, EventArgs e)
        {
            if ((sender as LButton).Text == "否")
            {
                dialogResult = DialogResult.No;
            }
            else
            {
                dialogResult = DialogResult.Cancel;
            }
            this.Close();
        }

        private void LButton_Ok_Click(object sender, EventArgs e)
        {
            if ((sender as LButton).Text == "是")
            {
                dialogResult = DialogResult.Yes;
            }
            else
            {
                dialogResult = DialogResult.OK;
            }
            this.Close();
        }
        private void LMessageBox_CloseButtonClick(object sender, MouseEventArgs e)
        {
            if (lButton_Cancel.Text == "否")
            {
                dialogResult = DialogResult.No;
            }
            else
            {
                dialogResult = DialogResult.Cancel;
            }
            this.Close();
        }

        private DialogResult dialogResult = DialogResult.Cancel;

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons,MessageBoxIcon icon = MessageBoxIcon.None)
        {
            LMessageBox box = new LMessageBox(text, caption, buttons, icon);
            box.ShowDialog();
            return box.dialogResult;
        }
    }
}