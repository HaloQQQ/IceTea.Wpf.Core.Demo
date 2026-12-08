using IceTea.Pure.Businesses.Event;
using IceTea.Pure.Businesses.HotKey.Global;
using IceTea.Wpf.Atom.Businesses.AppMessage;
using IceTea.Wpf.Atom.Businesses.HotKey.App;
using IceTea.Wpf.Atom.Contracts.MyEvents;
using IceTea.Wpf.Atom.ViewModels;
using IceTea.Wpf.Core.CustomControls;
using IceTea.Wpf.Core.Demo.Models;
using IceTea.Wpf.Core.Demo.Views.Controls;
using IceTea.Wpf.Core.Demo.Views.Controls.Buttons;
using IceTea.Wpf.Core.Demo.Views.Controls.TextBoxes;
using Prism.Commands;
using Prism.Regions;
using System.Windows;
using System.Windows.Input;

namespace IceTea.Wpf.Core.Demo.ViewModels.Controls
{
#pragma warning disable CS8618 // 在退出构造函数时，不可为 null 的字段必须包含非 null 值。
    internal class ControlsDemoViewModel : IceTeaViewModelBase
    {
        private static readonly Dictionary<string, string> PageMap = new()
        {
            ["按钮"] = nameof(ButtonsView),
            ["切换按钮"] = nameof(ToggleButtonsView),
            ["图标字体"] = nameof(IconFontView),
            ["单行文本"] = nameof(TextBox),
            ["多行文本"] = nameof(RichTextBox),
            ["密码框"] = nameof(PasswordBox),
            ["布局面板"] = nameof(Panels),
            ["虚拟化面板"] = nameof(VirtualizingPanels),
            ["选择器"] = nameof(Selectors),
            ["选项卡"] = nameof(TabControls),
            ["集合控件"] = nameof(ItemsControls),
            ["颜色与日期"] = nameof(Pickers),
            ["等待动画"] = nameof(WaitLoadsView),
            ["新控件"] = nameof(NewControlsView),
        };

        public ControlsDemoViewModel(IRegionManager regionManager, IGlobalHotKeyManager globalHotKeys, IAppHotKeyManager appHotKeys)
            : base(appHotKeys)
        {
            this.Title = "样式库Demo";
            InitTreeViewData();
            SelectDefaultPage();
            InitMenuData();
            InitDataGrid();
            InitCommands(regionManager);
            InitEvents();

            this.GlobalHotKeyManager = globalHotKeys;
            this.AppHotKeyManager = appHotKeys;
        }

        public IGlobalHotKeyManager GlobalHotKeyManager { get; }
        public IAppHotKeyManager AppHotKeyManager { get; }

        private void InitEvents()
        {
            CustomEventManager.Current.GetEvent<OpenSettingEvent>().Execute += OnOpenSettingEvent;
        }

        private void OnOpenSettingEvent() => this.IsEditingSetting = !this.IsEditingSetting;

        protected override void DisposeCore()
        {
            CustomEventManager.Current.GetEvent<OpenSettingEvent>().Execute -= OnOpenSettingEvent;

            base.DisposeCore();
        }

        private void SelectDefaultPage()
        {
            var group = Controls.First(n => n.Name == "基础控件");
            group.IsExpanded = true;
            group.Items.First(n => n.Name == "按钮").IsSelected = true;
        }

        private void InitCommands(IRegionManager regionManager)
        {
            NavigateToCommand = new DelegateCommand<object>(param =>
            {
                if (param is ControlNode node && node.Items.Count == 0
                    && PageMap.TryGetValue(node.Name, out var view))
                {
                    regionManager.RequestNavigate("ContentRegion", view);
                }
            });

            OpenPickColorCommand = new DelegateCommand(() =>
            {
                var window = new PickColorWindow { Owner = Application.Current.MainWindow };
                window.Show();
            });

            ShowInfoMessageCommand = new DelegateCommand(() =>
            {
                AppMessage.Show("这是一条普通提示", AppMessageType.Info);
                AppMessage.ShowModal("这是一条普通提示", AppMessageType.Info);
            });
            ShowSuccessMessageCommand = new DelegateCommand(() =>
            {
                AppMessage.Show("这是一条成功提示", AppMessageType.Success);
                AppMessage.ShowModal("这是一条成功提示", AppMessageType.Success);
            });
            ShowWarningMessageCommand = new DelegateCommand(() =>
            {
                AppMessage.Show("这是一条警告提示", AppMessageType.Warning);
                AppMessage.ShowModal("这是一条警告提示", AppMessageType.Warning);
            });
            ShowErrorMessageCommand = new DelegateCommand(() =>
            {
                AppMessage.Show("这是一条错误提示", AppMessageType.Error);
                AppMessage.ShowModal("这是一条错误提示", AppMessageType.Error);
            });
        }

        public ICommand NavigateToCommand { get; private set; }
        public ICommand OpenPickColorCommand { get; private set; }
        public ICommand ShowInfoMessageCommand { get; private set; }
        public ICommand ShowSuccessMessageCommand { get; private set; }
        public ICommand ShowWarningMessageCommand { get; private set; }
        public ICommand ShowErrorMessageCommand { get; private set; }

        private bool _isEditingSetting;
        public bool IsEditingSetting
        {
            get => _isEditingSetting;
            private set => SetProperty<bool>(ref _isEditingSetting, value);
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    RaisePropertyChanged(nameof(FilteredControls));
                }
            }
        }

        public IEnumerable<ControlNode> FilteredControls
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                {
                    return Controls;
                }

                var result = new List<ControlNode>();

                void Visit(IEnumerable<ControlNode> nodes)
                {
                    foreach (var node in nodes)
                    {
                        if (node.Items.Count == 0)
                        {
                            if (node.Name.ToLower().Contains(SearchText.ToLower()))
                            {
                                result.Add(new ControlNode(node.Name));
                            }
                            continue;
                        }

                        Visit(node.Items);
                    }
                }

                Visit(Controls);
                return result;
            }
        }

        public IEnumerable<DataItem> Datas { get; private set; }
        public IEnumerable<ControlNode> Controls { get; private set; }
        public IEnumerable<MenuNode> Menus { get; private set; }

        private void InitDataGrid()
        {
            this.Datas = new List<DataItem>()
            {
                new DataItem() { IsSelected = true, Name = "A", Address = "北京" },
                new DataItem() { IsSelected = false, Name = "B", Address = "上海" },
                new DataItem() { IsSelected = true, Name = "C", Address = "广州" }
            };
        }

        private void InitMenuData()
        {
            var list = new List<MenuNode>()
            {
                new MenuNode("文件")
                    .Add(new MenuNode("新建").Add(new MenuNode("项目"))
                    .Add(new MenuNode("仓库")))
                    .Add(new MenuNode("打开")),

                new MenuNode("编辑").Add(new MenuNode("转到")).Add(new MenuNode("查找和替换")),

                new MenuNode("视图").Add(new MenuNode("代码")).Add(new MenuNode("设计器"))
            };

            Menus = list;
        }

        private void InitTreeViewData()
        {
            var list = new List<ControlNode>()
            {
                new ControlNode("基础控件")
                    .Add(new ControlNode("按钮"))
                    .Add(new ControlNode("切换按钮"))
                    .Add(new ControlNode("图标字体"))
                    .Add(new ControlNode("单行文本"))
                    .Add(new ControlNode("多行文本"))
                    .Add(new ControlNode("密码框")),

                new ControlNode("布局容器")
                    .Add(new ControlNode("布局面板"))
                    .Add(new ControlNode("虚拟化面板")),

                new ControlNode("选择与集合")
                    .Add(new ControlNode("选择器"))
                    .Add(new ControlNode("选项卡"))
                    .Add(new ControlNode("集合控件"))
                    .Add(new ControlNode("颜色与日期")),

                new ControlNode("反馈与动画")
                    .Add(new ControlNode("等待动画"))
                    .Add(new ControlNode("新控件")),
            };

            Controls = list;
        }
    }
}