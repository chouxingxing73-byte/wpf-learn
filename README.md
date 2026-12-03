# WPF 学习路线

一个面向有 C# / .NET 和前端组件化经验开发者的 WPF 入门与面试学习仓库。每天的学习内容独立放在一个目录中，包含可运行代码、知识说明、练习任务和面试题。

## 环境要求

- Windows 10/11
- Visual Studio 2022
- 安装「.NET 桌面开发」工作负载
- 示例使用 .NET 8 WPF（目标框架：net8.0-windows）

> WPF 是 Windows 桌面 UI 框架，项目需要在 Windows 环境运行。

## 课程目录

| 课程 | 主题 | 核心内容 | 状态 |
|---|---|---|---|
| [第 1 天：XAML 基础语法](./Lessons/01-XamlBasics/) | XAML 入门 | Window、命名空间、控件、属性、布局容器、Code-behind | 已完成 |
| [第 2 天：WPF 布局系统](./Lessons/02-LayoutSystem/) | 布局 | Grid、StackPanel、DockPanel、WrapPanel、UniformGrid、尺寸与对齐 | 已完成 |
| [第 3 天：常用控件与事件处理](./Lessons/03-CommonControlsAndEvents/) | 控件与事件 | Button、TextBox、ComboBox、CheckBox、RadioButton、DatePicker、DataGrid、路由事件 | 已完成 |
| 04-数据绑定 Binding | 数据绑定 | DataContext、Binding、绑定模式、属性通知 | 计划中 |
| 05-MVVM 与命令 | 架构 | Model、View、ViewModel、ICommand、RelayCommand | 计划中 |
| 06-样式、资源与模板 | UI 定制 | Style、ResourceDictionary、DataTemplate、ControlTemplate | 计划中 |
| 07-异步与 UI 线程 | 并发 | async/await、Dispatcher、CancellationToken | 计划中 |
| 08-综合实战 | 项目整合 | 设备监控界面、服务层、HTTP、模拟设备数据 | 计划中 |

## 每天的目录结构

每一天都是一个独立目录，代码和练习互不混用：

~~~text
Lessons/
├── 01-XamlBasics/
│   ├── README.md
│   ├── InterviewQuestions.md
│   ├── XamlBasics.csproj
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml
│   └── MainWindow.xaml.cs
├── 02-LayoutSystem/
│   ├── README.md
│   ├── InterviewQuestions.md
│   ├── LayoutSystem.csproj
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml
│   └── MainWindow.xaml.cs
└── 03-CommonControlsAndEvents/
    ├── README.md
    ├── InterviewQuestions.md
    ├── CommonControlsAndEvents.csproj
    ├── App.xaml
    ├── App.xaml.cs
    ├── MainWindow.xaml
    └── MainWindow.xaml.cs
~~~

## 学习方式

每节课目录尽量保持统一结构：

- README.md：知识讲解、运行方法、与 Ext JS 的对比、练习任务。
- 可运行的 WPF 项目：完整 XAML 和 C# 示例。
- InterviewQuestions.md：面试题和参考答案。

建议先阅读当天 README，再自己敲一遍代码，最后完成练习并尝试回答面试题。

## 课程约定

- 示例优先使用清晰、容易运行的代码，不为了炫技引入不必要的第三方库。
- 每天的案例尽量独立运行，避免前一天的代码影响后一天。
- 面试题答案强调原理和实际开发场景，不只背定义。
- 学习进度以实际完成情况更新，不把计划中的知识写成已掌握技能。
