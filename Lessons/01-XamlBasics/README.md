# 第 1 课：XAML 基础语法

> 目标：理解 XAML 的作用、基本结构、命名空间、控件属性、属性元素语法，以及 XAML 与 C# Code-behind 的关系。

## 1. 学习目标

完成本课后，你应该能够：

- 看懂一个基础 WPF Window 的 XAML 结构。
- 解释 \`xmlns\`、\`xmlns:x\`、\`x:Class\`、\`x:Name\` 的作用。
- 使用标签、属性特性语法和属性元素语法描述界面。
- 理解 \`InitializeComponent()\` 如何把 XAML 界面加载到窗口中。
- 创建一个简单的设备信息登记窗口。

## 2. XAML 是什么

XAML（Extensible Application Markup Language）是一种声明式标记语言。WPF 使用 XAML 描述界面对象、对象之间的层级关系以及对象属性。

例如：

\`\`\`xml
<Button Content="查询" Width="100" Height="36"/>
\`\`\`

可以理解为：创建一个 Button 对象，并设置它的 Content、Width 和 Height 属性。

XAML 不是 HTML，也不是 C#。它采用 XML 风格的语法，但描述的是 .NET 对象及其属性。WPF 构建时会处理 XAML，通常将其编译为 BAML 等资源，运行时再加载并创建界面对象。

## 3. Window 的基本结构

\`\`\`xml
<Window x:Class="WpfLesson01.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="我的第一个 WPF 程序"
        Width="800"
        Height="500">
    <Grid>
        <TextBlock Text="Hello WPF"/>
    </Grid>
</Window>
\`\`\`

| 语法 | 含义 |
|---|---|
| \`Window\` | WPF 窗口对象，是本例的根元素 |
| \`x:Class\` | 指定与该 XAML 对应的 C# 部分类 |
| \`xmlns\` | 默认 XML 命名空间，映射 WPF 常用控件 |
| \`xmlns:x\` | 引入 XAML 语言命名空间，提供 x:Class、x:Name 等指令 |
| \`Title\` | 窗口标题 |
| \`Width / Height\` | 窗口宽度和高度 |
| \`Grid\` | 布局容器 |
| \`TextBlock\` | 文本显示控件 |

## 4. XAML 的两种属性写法

### 4.1 属性特性语法

直接在元素标签上设置简单属性：

\`\`\`xml
<Button Content="保存"
        Width="100"
        Height="36"/>
\`\`\`

### 4.2 属性元素语法

当属性值本身是集合或复杂对象时，可以使用属性元素语法：

\`\`\`xml
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto"/>
        <RowDefinition Height="*"/>
    </Grid.RowDefinitions>
</Grid>
\`\`\`

\`Grid.RowDefinitions\` 是 Grid 的属性元素，里面放置多个 RowDefinition 对象。

## 5. x:Name 与 C# 代码关联

\`\`\`xml
<TextBox x:Name="DeviceNameTextBox"/>
\`\`\`

在同一个 XAML 对应的代码后台中，可以通过名称访问控件：

\`\`\`csharp
DeviceNameTextBox.Text = "充电桩-001";
\`\`\`

只有需要从代码中访问的控件才通常需要命名，不必给每个控件都添加 x:Name。

## 6. x:Class、partial 与 InitializeComponent

XAML：

\`\`\`xml
<Window x:Class="WpfLesson01.MainWindow">
    ...
</Window>
\`\`\`

C#：

\`\`\`csharp
namespace WpfLesson01;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
\`\`\`

- \`x:Class\` 将 XAML 与指定命名空间、类名关联。
- \`partial\` 允许一个类由多个部分组成；构建过程会为 XAML 生成配套代码。
- \`InitializeComponent()\` 是生成代码提供的方法，用来加载并初始化 XAML 中声明的界面。

不要把 \`InitializeComponent()\` 理解为“创建整个应用程序”；它负责初始化当前 XAML 对应的组件。

## 7. 本课代码案例：设备信息登记窗口

项目文件：

- \`XamlBasics.csproj\`：WPF 项目配置。
- \`App.xaml\`：应用程序入口配置。
- \`MainWindow.xaml\`：窗口布局、控件、样式和事件声明。
- \`MainWindow.xaml.cs\`：按钮事件对应的 C# 代码。

### 运行步骤

1. 在 Windows 上使用 Visual Studio 2022 打开 \`XamlBasics.csproj\`。
2. 确认已安装「.NET 桌面开发」工作负载。
3. 目标框架为 .NET 8（\`net8.0-windows\`）。
4. 按 F5 运行，打开“设备信息登记”窗口。
5. 修改设备名称、编号和位置，点击“保存设备”；点击“清空”观察事件处理结果。

也可以在 Windows 终端进入本目录后执行：

\`\`\`powershell
dotnet restore
dotnet run
\`\`\`

## 8. 与 Ext JS 的概念对比

你有 Ext JS 经验，可以用下面的对应关系建立直觉。注意这些是概念类比，不是严格的一一映射。

| Ext JS | WPF | 说明 |
|---|---|---|
| Component | Control / FrameworkElement | UI 元素或控件 |
| Container | Panel / ContentControl | 承载其他 UI 元素的容器 |
| \`xtype: 'textfield'\` | \`TextBox\` | 文本输入 |
| \`xtype: 'button'\` | \`Button\` | 按钮 |
| \`layout: 'vbox'\` | \`StackPanel Orientation="Vertical"\` | 垂直排列 |
| \`layout: 'hbox'\` | \`StackPanel Orientation="Horizontal"\` | 水平排列 |
| \`itemId / reference\` | \`x:Name\` | 为元素建立可引用名称，机制并不完全相同 |
| \`listeners / handler\` | \`Click="SaveButton_Click"\` | 事件处理入口 |
| 组件配置对象 | XAML 元素及属性 | 声明式描述 UI |

一个重要区别：Ext JS 的界面通常在 JavaScript 中通过配置对象创建；WPF 常用 XAML 描述界面对象树，再由 C# 代码或 ViewModel 提供行为和数据。

本课为了理解 XAML，先使用简单的 Code-behind 事件。后续学习 Binding 和 MVVM 时，会把业务操作逐步从窗口代码中分离出去。

## 9. 本课练习

请基于当前案例自行完成：

- [ ] 修改窗口标题为“我的设备管理工具”。
- [ ] 增加一个“设备型号”标签和输入框。
- [ ] 调整 Grid 的行定义，让新增字段排列整齐。
- [ ] 增加一个“重置”按钮，点击后清空所有输入框。
- [ ] 将窗口背景色改为自己喜欢的颜色。
- [ ] 不看示例，解释 x:Class、xmlns:x、x:Name 和 InitializeComponent 的作用。

### 自测标准

- 程序可以正常启动。
- 新增控件显示在预期位置。
- 保存和重置按钮可以正常工作。
- 能说清楚界面由 XAML 描述、交互代码由 C# 处理。

## 10. 面试题

请阅读同目录下的 [InterviewQuestions.md](./InterviewQuestions.md)，先尝试自己回答，再查看参考答案。

## 下一课预告

第 2 课：WPF 布局系统。重点学习 Grid、StackPanel、DockPanel，以及 Auto、*、固定尺寸等布局规则。
