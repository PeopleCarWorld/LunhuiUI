//using System;
//using System.ComponentModel;
//using System.ComponentModel.Design;
//using System.Drawing;
//using System.Windows.Forms;
//using System.Windows.Forms.Design;

//namespace LunHuiUI.LControls
//{
//    public class LFlowLayoutPanelDesigner : ParentControlDesigner
//    {
//        private LFlowLayoutPanel2 _panel;
//        private IDesignerHost _designerHost;

//        public override void Initialize(IComponent component)
//        {
//            base.Initialize(component);
//            _panel = component as LFlowLayoutPanel2;
//            _designerHost = GetService(typeof(IDesignerHost)) as IDesignerHost;

//            if (_panel != null && _panel.InnerFlowPanel != null)
//            {
//                // 1. 激活内部设计模式（让它能接收子控件）
//                EnableDesignMode(_panel.InnerFlowPanel, "InnerFlowPanel");

//                // 2. 【核心终极必杀】：通过设计器底层服务，强行给内部面板加上“锁定”属性！
//                // 这样你在设计器里鼠标点击它时，就会像点到了锁定的控件一样，穿透到外层。
//                if (_designerHost != null)
//                {
//                    PropertyDescriptor lockedProperty = TypeDescriptor.GetProperties(_panel.InnerFlowPanel)["Locked"];
//                    lockedProperty?.SetValue(_panel.InnerFlowPanel, true);
//                }
//            }
//        }

//        // 暴露选择规则，防止内部面板被选中
//        public override SelectionRules SelectionRules
//        {
//            get
//            {
//                if (Control is LFlowLayoutPanel2)
//                    return SelectionRules.Moveable | SelectionRules.Visible | SelectionRules.AllSizeable;
//                if (Control is FlowLayoutPanel)
//                    return SelectionRules.None;
//                return base.SelectionRules;
//            }
//        }

//        // 拦截鼠标命中测试，彻底屏蔽内部面板
//        protected override bool GetHitTest(Point point)
//        {
//            if (_panel != null && _panel.InnerFlowPanel != null)
//            {
//                Point innerPoint = _panel.InnerFlowPanel.PointToClient(_panel.PointToScreen(point));
//                if (_panel.InnerFlowPanel.ClientRectangle.Contains(innerPoint))
//                {
//                    return false; // 强制穿透给外层
//                }
//            }
//            return base.GetHitTest(point);
//        }
//    }
//}