using IceTea.Wpf.Atom.Businesses.AppMessage;
using Prism.Commands;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace IceTea.Wpf.Core.Demo.Views.Controls.Buttons
{
    /// <summary>
    /// IconFontView.xaml 的交互逻辑
    /// </summary>
    public partial class IconFontView : UserControl
    {
        public IconFontView()
        {
            CopyIconCodeCommand = new DelegateCommand<object>(parameter =>
            {
                if (parameter is string toolTip && !string.IsNullOrEmpty(toolTip))
                {
                    var code = "&" + toolTip;
                    Clipboard.SetText(code);
                    AppMessage.Show($"已复制 {code}", AppMessageType.Success);
                }
            });
            InitializeComponent();
        }

        public ICommand CopyIconCodeCommand { get; }
    }
}