using LunHuiUI.LEnums;
using LunHuiUI.LForms;
using LunHuiUI.LThemes;
using System;

namespace LunHuiUIDemo
{
    public partial class ThemeForm : LForm
    {
        public ThemeForm()
        {
            InitializeComponent();
            InitThemeComboBox();
        }
        /// <summary>
        /// 加载下拉列表
        /// </summary>
        private void InitThemeComboBox()
        {
            // 1. 获取枚举所有值
            var themes = Enum.GetValues(typeof(LThemeColor));

            // 2. 绑定到 ComboBox
            cmbTheme.DataSource = themes;

            // 3. 设置当前选中项为当前的全局主题
            cmbTheme.SelectedItem = LunHuiUI.LThemes.LThemeManager.CurrentTheme;

            // 4. 绑定选择改变事件（防止在初始化时误触发，所以要在绑定完后再加事件）
            cmbTheme.SelectedIndexChanged += CmbTheme_SelectedIndexChanged;
        }

        private void CmbTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTheme.SelectedItem is LThemeColor selectedTheme)
            {
                // 切换全局主题
                LThemeManager.SetTheme(selectedTheme);
            }
        }
    }
}
