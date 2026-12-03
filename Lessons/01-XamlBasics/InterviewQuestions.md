# 第 1 课面试题：XAML 基础语法

建议先遮住参考答案，自己口头回答。面试时尽量结合代码解释，而不是只背定义。

## 1. 什么是 XAML？

**参考答案：**

XAML 是一种声明式标记语言，WPF 使用它描述界面对象、对象层级以及对象属性。它采用 XML 风格语法，但不是 HTML；它描述的是 .NET 对象。WPF 构建时会处理 XAML，通常编译为 BAML 等资源，运行时加载并创建界面对象。

## 2. XAML 和 XML 有什么关系？

**参考答案：**

XAML 使用 XML 的元素、属性、命名空间和嵌套结构等语法规则，但两者用途不同。XML 是通用标记语言规范；XAML 是用于声明和初始化对象的语言，WPF 用它描述 UI。

## 3. WPF 窗口中的 xmlns 和 xmlns:x 分别有什么作用？

**参考答案：**

- 默认的 \`xmlns\` 指向 WPF Presentation 命名空间，里面包含 Window、Grid、Button、TextBox 等常用 UI 类型。
- \`xmlns:x\` 指向 XAML 语言命名空间，提供 x:Class、x:Name、x:Key 等 XAML 指令。

## 4. x:Class 有什么作用？

**参考答案：**

\`x:Class\` 指定当前 XAML 文件对应的 C# 类的完整名称（命名空间加类名）。例如 \`WpfLesson01.MainWindow\` 对应 C# 中的 \`namespace WpfLesson01\` 和 \`MainWindow\` 类。构建时生成的代码会与该部分类合并。

## 5. 为什么 MainWindow 通常声明为 partial？

**参考答案：**

因为窗口类的代码分布在手写的 \`MainWindow.xaml.cs\` 和由 XAML 构建过程生成的代码中。partial 允许同一个类拆分在多个文件里，最终编译为一个类。

## 6. InitializeComponent() 的作用是什么？

**参考答案：**

它是 WPF 构建过程生成的初始化方法，用来加载当前窗口对应的 XAML 资源、创建界面元素并完成连接。这样代码后台才能访问 XAML 中声明的命名控件。

## 7. x:Name 和 Name 有什么区别？

**参考答案：**

\`x:Name\` 是 XAML 语言指令，用于给 XAML 对象命名并注册到名称作用域。很多 WPF FrameworkElement 控件本身也有 Name 属性，因此常见控件上两种写法通常达到相同的命名效果；但 x:Name 也能用于没有自身 Name 属性、但需要在 XAML 中命名的对象。初学时统一使用 x:Name 即可。

## 8. XAML 中属性特性语法和属性元素语法有什么区别？

**参考答案：**

属性特性语法直接把简单属性写在标签上，例如 \`<Button Content="保存"/>\`。属性元素语法通过嵌套元素设置复杂属性或集合，例如 \`<Grid.RowDefinitions>\`。两者都是在描述对象属性，只是表达形式不同。

## 9. Grid 和 StackPanel 是什么？

**参考答案：**

它们都是 WPF 布局面板。Grid 通过行和列组织子元素，适合表单和复杂布局；StackPanel 按水平或垂直方向依次排列子元素。布局细节会在第 2 课展开。

## 10. Window.Resources 和 StaticResource 是什么？

**参考答案：**

Resources 用于定义可复用资源，例如 Style、Brush、模板等。StaticResource 是标记扩展，用于在 XAML 中查找并引用已定义的资源。例如：

\`\`\`xml
<TextBlock Style="{StaticResource FieldTitleStyle}"/>
\`\`\`

本课示例用它复用字段标题样式和按钮样式。

## 11. Click="SaveButton_Click" 是什么机制？

**参考答案：**

这是在 XAML 中为按钮的 Click 事件指定 C# 事件处理方法。方法需要符合事件委托签名，例如：

\`\`\`csharp
private void SaveButton_Click(object sender, RoutedEventArgs e)
{
    // 处理按钮点击
}
\`\`\`

WPF 的 Button Click 属于路由事件。当前先掌握事件关联方式，后续再深入路由事件和 MVVM 命令。

## 12. 为什么不把所有界面和业务逻辑都写在 XAML 或 Code-behind 中？

**参考答案：**

XAML 主要描述界面结构和外观；Code-behind 可以处理少量界面事件。若把大量业务逻辑都放在窗口代码中，会导致 UI 和业务耦合、难以测试和维护。复杂应用通常采用 MVVM，把界面状态和操作放在 ViewModel 中，通过数据绑定和 ICommand 连接 View。

## 13. XAML 是运行时逐行解释的吗？

**参考答案：**

常规 WPF 项目构建时会处理 XAML，通常将其编译成 BAML 等资源并嵌入程序集。运行时由 WPF 加载这些资源并创建对象，而不是像脚本那样简单地逐行解释 XAML 源文本。

## 14. x:Key 有什么作用？

**参考答案：**

在资源字典中给资源指定键，之后可以通过 StaticResource 等方式按键引用。例如：

\`\`\`xml
<SolidColorBrush x:Key="AccentBrush" Color="#2563EB"/>
\`\`\`

引用：

\`\`\`xml
<TextBlock Foreground="{StaticResource AccentBrush}"/>
\`\`\`

## 15. WPF 中的控件都必须写 x:Name 吗？

**参考答案：**

不需要。只有当代码后台、绑定或其他逻辑需要按名称引用该元素时，才需要命名。纯展示用途的 TextBlock 等控件通常不必命名。

---

## 自测评分

- 12～15 题能清楚回答：基础语法掌握较好。
- 8～11 题能回答：建议回到案例中逐个验证。
- 少于 8 题：重新阅读 README，并亲手修改 XAML。

重点不是背答案，而是能够打开案例，指出每个语法对应的代码位置。
