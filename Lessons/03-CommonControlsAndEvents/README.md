# 第 3 课：WPF 常用控件与事件处理

> 学习目标：认识常用输入、选择和数据展示控件，理解 XAML 如何把事件连接到 C# 方法，完成一个可以新增、选择和删除工单的交互界面。

## 1. 本课完成后，你应该能够

- 认识 Button、TextBox、ComboBox、CheckBox、RadioButton、DatePicker、DataGrid。
- 使用 x:Name 在 C# 后台代码中访问 XAML 控件。
- 使用 Click、TextChanged、SelectionChanged、Checked 等常见事件。
- 理解事件处理方法中的 sender 和 e。
- 完成简单的表单校验、数据读取和界面反馈。
- 理解 WPF 路由事件的冒泡、隧道和直接三种路由策略。
- 看懂 DataGrid 如何接收一组数据并展示出来。

## 2. 控件是什么？

可以把控件理解成界面上的“工具”：

- Button：按钮，用户点击后执行操作。
- TextBox：文本输入框，用户输入文字。
- ComboBox：下拉选择框，从多个选项中选择一个。
- CheckBox：复选框，表示一个可以独立勾选的选项。
- RadioButton：单选按钮，同一组中通常只能选择一个。
- DatePicker：日期选择器。
- DataGrid：表格，用来展示多行、多列的数据。

控件和布局容器不是一回事：

| 类型 | 主要职责 | 例子 |
|---|---|---|
| 布局容器 | 安排子元素的位置和大小 | Grid、StackPanel、DockPanel |
| 交互控件 | 接收输入、展示内容、响应操作 | Button、TextBox、ComboBox |
| 数据展示控件 | 按行或列表展示数据 | ListBox、ListView、DataGrid |

可以这样记忆：Grid 负责安排控件住在哪里，Button 和 TextBox 负责与用户交互。

## 3. x:Name：给控件起一个名字

如果希望在 C# 代码中读取某个 TextBox 的内容，需要给它一个名字：

~~~xml
<TextBox x:Name="DeviceNameTextBox"/>
~~~

然后在 MainWindow.xaml.cs 中就可以访问它：

~~~csharp
string deviceName = DeviceNameTextBox.Text;
~~~

x:Name 的作用不是设置控件显示出来的文字，而是为 XAML 中的对象提供一个可在代码中引用的名称。

注意区分：

- x:Name：控件在代码中的名字。
- Text：TextBox 当前输入的文本。
- Content：Button 等内容控件显示的内容。

例如：

~~~xml
<Button x:Name="SaveButton" Content="保存"/>
~~~

SaveButton 是代码中使用的名字，保存是用户在界面上看到的文字。

## 4. Button：按钮与 Click 事件

### 4.1 在 XAML 中声明事件

~~~xml
<Button Content="提交工单"
        Click="SubmitButton_Click"/>
~~~

Click="SubmitButton_Click" 表示：用户点击按钮时，调用 C# 中名为 SubmitButton_Click 的事件处理方法。

### 4.2 在 C# 中编写事件处理方法

~~~csharp
private void SubmitButton_Click(object sender, RoutedEventArgs e)
{
    MessageBox.Show("提交成功");
}
~~~

方法参数：

- sender：触发事件的对象。这里通常就是被点击的 Button。
- e：事件参数，包含本次事件相关的信息。
- RoutedEventArgs：WPF 中常见的路由事件参数类型。

事件处理方法的名称可以自己取，但 XAML 中填写的名称必须与 C# 方法名称一致，方法签名也必须符合对应事件的委托要求。

## 5. TextBox：读取用户输入

~~~xml
<TextBox x:Name="DeviceNameTextBox"
         TextChanged="DeviceNameTextBox_TextChanged"/>
~~~

读取文本：

~~~csharp
string name = DeviceNameTextBox.Text;
~~~

TextChanged 事件会在文本发生变化时触发：

~~~csharp
private void DeviceNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
{
    string currentText = DeviceNameTextBox.Text;
    DeviceNamePreviewTextBlock.Text = currentText;
}
~~~

常见属性：

| 属性 | 作用 |
|---|---|
| Text | 当前文本 |
| MaxLength | 最大输入字符数 |
| AcceptsReturn | 是否允许回车换行 |
| TextWrapping | 是否自动换行 |
| IsReadOnly | 是否只读 |
| IsEnabled | 是否可操作 |

注意：TextChanged 适合做输入过程中的反馈，例如字符计数、即时预览。真正提交时仍然要再次进行数据校验。

## 6. ComboBox：下拉选择

~~~xml
<ComboBox x:Name="DeviceTypeComboBox"
          SelectedIndex="0"
          SelectionChanged="DeviceTypeComboBox_SelectionChanged">
    <ComboBoxItem Content="交流充电桩"/>
    <ComboBoxItem Content="直流充电桩"/>
    <ComboBoxItem Content="储能设备"/>
</ComboBox>
~~~

常见属性：

- Items：选项集合。
- SelectedIndex：当前选中项的索引，从 0 开始。
- SelectedItem：当前选中的对象。
- SelectedValue：当前选中项对应的值。
- SelectionChanged：选中项发生变化时触发。

在本课案例中，选项是 ComboBoxItem，所以可以这样读取：

~~~csharp
if (DeviceTypeComboBox.SelectedItem is ComboBoxItem item)
{
    string deviceType = item.Content?.ToString() ?? "";
}
~~~

如果以后使用数据绑定，ComboBox 还可以通过 ItemsSource、DisplayMemberPath、SelectedValuePath 等属性绑定业务数据。那部分放到第 4 课学习。

## 7. CheckBox 和 RadioButton：勾选与单选

### 7.1 CheckBox：可以独立勾选

~~~xml
<CheckBox x:Name="NeedShutdownCheckBox"
          Content="需要停机维护"/>
~~~

读取状态：

~~~csharp
bool needShutdown = NeedShutdownCheckBox.IsChecked == true;
~~~

IsChecked 是 bool? 类型，因为它可能是 true、false 或 null（三态复选框）。

多个 CheckBox 之间默认互不排斥，可以同时勾选。

### 7.2 RadioButton：同组互斥

~~~xml
<RadioButton Content="高"
             GroupName="Priority"
             IsChecked="True"/>
<RadioButton Content="普通"
             GroupName="Priority"/>
<RadioButton Content="低"
             GroupName="Priority"/>
~~~

相同 GroupName 的 RadioButton 构成一组，通常只能选中一个。

读取方式：

~~~csharp
string priority =
    PriorityHighRadio.IsChecked == true ? "高" :
    PriorityLowRadio.IsChecked == true ? "低" : "普通";
~~~

记忆：

- CheckBox：多个选项可以同时勾选。
- RadioButton：同一组中选择一个。

## 8. DatePicker：日期选择

~~~xml
<DatePicker x:Name="PlannedDatePicker"/>
~~~

设置默认日期：

~~~csharp
PlannedDatePicker.SelectedDate = DateTime.Today;
~~~

读取用户选择的日期：

~~~csharp
DateTime? plannedDate = PlannedDatePicker.SelectedDate;
~~~

SelectedDate 是可空日期类型，用户可能没有选择日期，因此提交时需要判断是否为空。

## 9. DataGrid：表格数据展示

DataGrid 常用于管理后台、设备管理、工单管理等场景。

本课示例通过 ObservableCollection 保存工单，并把集合设置为 DataGrid 的 ItemsSource：

~~~csharp
private readonly ObservableCollection<WorkOrderRow> _orders = new();

public MainWindow()
{
    InitializeComponent();
    OrdersDataGrid.ItemsSource = _orders;
}
~~~

添加一条数据：

~~~csharp
_orders.Add(new WorkOrderRow
{
    OrderNo = "WO-0001",
    DeviceName = "充电桩 A01",
    DeviceType = "交流充电桩"
});
~~~

删除一条数据：

~~~csharp
_orders.Remove(selectedOrder);
~~~

为什么这里使用 ObservableCollection？

- List<T> 适合保存一组对象，但集合增删后不会主动通知 WPF 更新界面。
- ObservableCollection<T> 在集合增加、删除、移动项目时会发出集合变化通知。
- DataGrid 监听集合变化后，可以同步更新行。

本课只需要理解 ItemsSource 是表格的数据来源，ObservableCollection 用来通知集合发生变化。数据绑定的完整机制、DataContext 和 INotifyPropertyChanged 会在第 4 课展开。

## 10. 事件处理：从 XAML 到 C#

### 10.1 常见事件

| 控件 | 常见事件 | 触发时机 |
|---|---|---|
| Button | Click | 用户点击按钮 |
| TextBox | TextChanged | 输入文本发生变化 |
| ComboBox | SelectionChanged | 选中项发生变化 |
| ListBox | SelectionChanged | 选中项发生变化 |
| CheckBox | Checked / Unchecked | 勾选状态变化 |
| RadioButton | Checked | 被选中 |
| DataGrid | SelectionChanged | 当前选中行变化 |

### 10.2 sender 和 e

~~~csharp
private void PriorityRadioButton_Checked(object sender, RoutedEventArgs e)
{
    if (sender is RadioButton radioButton)
    {
        string priority = radioButton.Content?.ToString() ?? "";
    }
}
~~~

sender 指向触发事件的控件。多个 RadioButton 可以共用一个事件处理方法，通过 sender 判断到底是哪一个控件触发了事件。

### 10.3 WPF 路由事件

WPF 的部分 UI 事件不仅属于触发它的控件，还可以沿着元素树传播，这类事件称为路由事件。

常见路由策略：

| 策略 | 传播方式 | 例子 |
|---|---|---|
| Bubbling 冒泡 | 从触发元素向父元素传播 | Click |
| Tunneling 隧道 | 从父元素向子元素传播 | PreviewMouseDown |
| Direct 直接 | 只在源元素上触发 | 部分普通事件 |

可以把冒泡理解成：孩子先收到事件，然后逐层通知父容器。

可以把隧道理解成：父容器先收到预览事件，再传到具体控件。

事件参数中的 e.Handled = true 可以标记事件已经处理，阻止后续路由阶段继续按常规方式处理该事件。它不是所有事件都能随意使用的“全局取消开关”，具体行为还要看事件类型和路由过程。

## 11. 本课代码案例：设备维护工单登记

当前目录包含一个独立的 WPF 项目。

### 页面功能

1. 输入设备名称。
2. 选择设备类型。
3. 选择计划维护日期。
4. 选择工单优先级。
5. 勾选是否需要停机维护。
6. 填写维护说明。
7. 点击提交，进行基本校验并新增一条工单。
8. 在 DataGrid 中选择工单，查看当前选择。
9. 删除选中的工单。
10. 点击重置，清空表单。

### 文件说明

| 文件 | 作用 |
|---|---|
| App.xaml | 配置应用程序启动窗口 |
| App.xaml.cs | 应用程序入口类 |
| MainWindow.xaml | 工单登记界面和控件事件声明 |
| MainWindow.xaml.cs | 事件处理、表单校验、集合增删 |
| CommonControlsAndEvents.csproj | 独立 WPF 项目配置 |
| InterviewQuestions.md | 本课面试题和参考答案 |

### 运行步骤

1. 在 Windows 上使用 Visual Studio 2022 打开 CommonControlsAndEvents.csproj。
2. 确认已安装「.NET 桌面开发」工作负载。
3. 按 F5 运行。
4. 输入设备名称、选择设备类型和日期。
5. 点击提交工单，观察 DataGrid 新增一行。
6. 选择表格中的一行，再点击删除选中工单。
7. 修改文本、优先级和设备类型，观察右侧预览变化。

也可以在 Windows 终端进入本目录执行：

~~~powershell
dotnet restore
dotnet run
~~~

### 建议阅读代码的顺序

1. 先看 MainWindow.xaml，找到 x:Name 和 Click、TextChanged 等事件声明。
2. 再看 MainWindow.xaml.cs 的构造函数，理解 InitializeComponent()。
3. 找到 SubmitButton_Click，跟踪一次完整的表单提交。
4. 找到 TextBox、ComboBox、RadioButton 对应的事件处理方法。
5. 找到 OrdersDataGrid.ItemsSource，理解表格数据从哪里来。
6. 找到 _orders.Add 和 _orders.Remove，观察集合变化如何更新表格。

## 12. 与 Ext JS 的概念对比

| Ext JS | WPF | 说明 |
|---|---|---|
| Ext.button.Button | Button | 按钮 |
| Ext.form.field.Text | TextBox | 文本输入 |
| Ext.form.field.ComboBox | ComboBox | 下拉选择 |
| Ext.form.field.Checkbox | CheckBox | 复选框 |
| Ext.form.field.Radio | RadioButton | 单选按钮 |
| Ext.grid.Panel | DataGrid | 表格数据展示 |
| listeners: { click: ... } | Click="..." | 声明事件处理逻辑 |
| handler: function() {} | C# 事件处理方法 | 响应用户操作 |
| store | ItemsSource / 集合 | 为列表或表格提供数据 |

二者思路相似：控件负责显示和交互，事件负责响应用户操作，数据集合负责保存要展示的数据。

但实现方式不同：

- Ext JS 通常通过 JavaScript 配置组件和监听器。
- WPF 使用 XAML 描述界面，再通过 C# 事件处理方法响应操作。
- WPF 后续通常会使用 Binding 和 MVVM 减少界面与后台代码的直接耦合。

## 13. 本课练习任务

请在当前案例基础上完成：

- [ ] 新增一个 TextBox，输入设备安装地点。
- [ ] 给设备名称增加长度校验，至少输入 3 个字符才能提交。
- [ ] 增加一个 CheckBox，表示是否需要备件。
- [ ] 增加一个 RadioButton 组，选择工单来源：APP、电话、后台。
- [ ] 新增一个按钮，点击后弹出当前表单摘要。
- [ ] 增加一个 ComboBox，用于筛选高优先级工单（可先只完成筛选条件读取）。
- [ ] 在 DataGrid 选中行后，显示该工单的编号和设备名称。
- [ ] 删除工单前增加确认提示。

### 自测标准

- 程序可以正常启动。
- 点击提交时，空设备名称会被拦截。
- 能够读取 TextBox、ComboBox、CheckBox、RadioButton 和 DatePicker 的值。
- 能说清楚 x:Name 和 Content 的区别。
- 能说清楚 Click 与 TextChanged 的触发时机。
- 能解释 sender 和 e。
- 能说清楚 List<T> 与 ObservableCollection<T> 在集合变化通知上的区别。

## 14. 下一课预告

第 4 课：WPF 数据绑定 Binding。学习 DataContext、Binding、OneWay、TwoWay、UpdateSourceTrigger、INotifyPropertyChanged 和 ObservableCollection 的使用方式。
