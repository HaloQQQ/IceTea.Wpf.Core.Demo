# IceTea.Wpf.Core.Demo

`IceTea.Wpf.Core` 的样式与控件演示程序（Prism.DryIoc），目标框架：`net462` / `net6.0-windows` / `net8.0-windows`。

## 界面结构

- 左侧是固定宽度的控件目录，顶部搜索框可按名称过滤；每个目录项对应右侧一个演示页。
- 每个演示页统一带**页头说明**、自适应内容区和可展开的 **「对应 XAML 写法」** 片段，方便对照源码学习。
- 标题栏右侧的设置按钮（`Alt+M`）滑出设置抽屉，里面是 `ThemeSwitcher`（15 套主题）和应用快捷键列表。
- 主窗口常驻 `GlobalMessageToast`，任意页面调用 `AppMessage.Show(text, type)` 都会从内容区上方浮出提示。

## 演示内容

- 基础控件：按钮 / 切换按钮 / 图标字体 / 单行文本 / 多行文本 / 密码框
- 布局：网格、堆叠、停靠、画布、边框、滚动视图，以及六种虚拟化面板
- 选择与集合：ComboBox、ThemeSwitcher 自定义 ItemTemplate、DataGrid、ListBox、TabControl、Menu、ContextMenu、TreeView
- 输入与动画：ColorPicker、Calendar、DatePicker、九种等待动画
- 新控件：全局消息浮层、取色窗口、托盘图标（仅展示 API，不接管窗口退出行为）

## 资源与主题

`App.xaml` 只合并 `All.xaml`（控件样式字典 + `LightTheme` 兜底），不写死主题；真正生效的主题由设置抽屉里的 `ThemeSwitcher` 挂到 `Application.Current.Resources`，换主题时会摘掉旧字典。自定义样式请一律用 `{DynamicResource}`，否则换肤不生效。

```xml
<ResourceDictionary Source="pack://application:,,,/IceTea.Wpf.Core;component/Resources/All.xaml" />
```

## 构建

```bash
dotnet build IceTea.Wpf.Core.Demo.csproj -f net8.0-windows
```

项目通过 `ProjectReference` 直接引用同级目录的 `..\IceTea\IceTea.Wpf.Core`，不依赖 NuGet 上的旧版包。
