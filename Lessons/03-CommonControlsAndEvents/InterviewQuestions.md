# 第 3 课：常用控件与事件处理——面试题

建议先自己回答，再看参考答案。回答时尽量结合本课的设备维护工单案例。

## 一、基础控件

### 1. WPF 中常见的控件有哪些？分别用于什么场景？

参考答案：

- Button：执行操作，例如提交、删除、刷新。
- TextBox：接收文本输入。
- ComboBox：从多个选项中选择一个。
- CheckBox：表示可以独立勾选的选项。
- RadioButton：同一组中互斥选择。
- DatePicker：选择日期。
- ListBox / ListView：展示可选择的列表。
- DataGrid：以表格形式展示多行多列数据。

### 2. x:Name 和 Content 有什么区别？

参考答案：

- x:Name 用来给 XAML 对象命名，方便在代码中引用。
- Content 是内容控件的内容，例如 Button 上显示的文字。
- x:Name 不决定用户看到什么，Content 决定按钮显示什么。

例如：

~~~xml
<Button x:Name="SaveButton" Content="保存"/>
~~~

代码中通过 SaveButton 访问按钮对象，界面显示“保存”。

### 3. 如何在 C# 后台代码中获取 TextBox 的内容？

参考答案：

给 TextBox 设置 x:Name，然后读取它的 Text 属性：

~~~xml
<TextBox x:Name="NameTextBox"/>
~~~

~~~csharp
string name = NameTextBox.Text;
~~~

实际提交前还需要做空值、长度和格式校验。

### 4. Button 的 Click 事件如何关联到 C# 方法？

参考答案：

XAML：

~~~xml
<Button Content="保存" Click="SaveButton_Click"/>
~~~

C#：

~~~csharp
private void SaveButton_Click(object sender, RoutedEventArgs e)
{
    MessageBox.Show("保存成功");
}
~~~

XAML 声明事件处理方法名称，WPF 在初始化界面时完成事件关联。方法名称和参数签名需要符合对应事件委托。

### 5. sender 和 e 分别是什么？

参考答案：

- sender：触发事件的对象，通常可以转换为具体控件类型。
- e：事件参数，包含本次事件相关信息。

多个控件共用同一个事件处理方法时，可以通过 sender 判断具体是哪一个控件触发了事件。

### 6. TextChanged 和 Click 有什么区别？

参考答案：

- TextChanged：文本发生变化时触发，适合字符计数、输入预览等。
- Click：用户点击按钮时触发，适合提交、删除、查询等操作。

TextChanged 不适合直接承担最终提交校验，提交时应该再次校验完整数据。

## 二、选择控件与数据展示

### 7. CheckBox 和 RadioButton 有什么区别？

参考答案：

- CheckBox 可以独立勾选，多个 CheckBox 可以同时选中。
- RadioButton 通过 GroupName 分组，同组通常只能选中一个。

例如“需要停机”适合 CheckBox，“优先级高/普通/低”适合 RadioButton。

### 8. 如何获取 ComboBox 当前选择的值？

参考答案：

可以通过 SelectedItem、SelectedIndex 或 SelectedValue 获取。

本课的 ComboBox 使用 ComboBoxItem，因此可以这样读取：

~~~csharp
if (DeviceTypeComboBox.SelectedItem is ComboBoxItem item)
{
    string value = item.Content?.ToString() ?? "";
}
~~~

SelectedIndex 从 0 开始。实际业务中还要处理没有选择任何选项的情况。

### 9. SelectionChanged 事件什么时候触发？

参考答案：

当列表类控件的选择发生变化时触发，例如 ComboBox、ListBox、DataGrid。

可以在事件中读取 SelectedItem，获取当前选中的对象。

### 10. DataGrid 的 ItemsSource 有什么作用？

参考答案：

ItemsSource 用来指定 DataGrid 展示的数据集合。集合中的每个对象通常对应表格中的一行，属性可以生成或映射为列。

本课通过：

~~~csharp
OrdersDataGrid.ItemsSource = _orders;
~~~

将工单集合设置为 DataGrid 的数据来源。

### 11. List<T> 和 ObservableCollection<T> 有什么区别？

参考答案：

- List<T> 是普通集合，提供添加、删除、遍历等操作。
- ObservableCollection<T> 在集合增删等变化时会发出通知。
- WPF 的列表控件可以监听集合变化，从而自动刷新显示。

注意：ObservableCollection 主要通知集合结构变化。如果集合中某个对象的属性发生变化，还需要对象实现 INotifyPropertyChanged，才能可靠地通知界面刷新。这个机制在第 4 课学习。

## 三、WPF 事件机制

### 12. 什么是 WPF 路由事件？

参考答案：

路由事件可以沿着元素树传播，不一定只在最初触发事件的控件上处理。

例如按钮位于 Grid 中，按钮触发的某些事件可以继续传递到父级元素。

路由事件有三种常见策略：

- 冒泡：从源元素向父元素传播。
- 隧道：从父元素向源元素传播。
- 直接：只在源元素上触发。

### 13. 冒泡事件和隧道事件有什么区别？

参考答案：

冒泡事件从子元素向父元素传播；隧道事件从父元素向子元素传播。

例如：

- Button.Click 是常见的冒泡路由事件。
- PreviewMouseDown 是常见的隧道路由事件。

隧道事件通常以 Preview 开头，可以在具体控件处理输入之前观察或处理事件。

### 14. e.Handled = true 有什么作用？

参考答案：

它用于标记当前路由事件已经处理，通常会阻止事件继续按常规路由过程传递给后续处理程序。

但它不是所有事件都能通用的取消机制，具体效果还受事件类型和路由过程影响。

### 15. 为什么不建议把所有业务逻辑都写在 Click 事件中？

参考答案：

如果事件处理方法同时负责界面读取、数据校验、业务计算、数据库访问和异常处理，会导致窗口代码越来越复杂，也难以测试和维护。

实际项目中可以逐步拆分：

- 界面事件：负责接收用户操作。
- ViewModel：负责界面状态和命令。
- Service：负责业务逻辑。
- Repository 或数据访问层：负责数据持久化。

后续学习 MVVM 时会进一步理解这种职责划分。

### 16. WPF 的 UI 线程被耗时操作阻塞会发生什么？

参考答案：

WPF 的界面更新和大部分控件交互由 UI 线程负责。如果在 UI 线程执行耗时同步操作，消息循环无法及时处理输入和绘制，界面就可能卡顿或无响应。

后续可以使用 async/await 将 I/O 操作异步化，并在需要时通过 Dispatcher 回到 UI 线程更新界面。本主题会在后续异步课程展开。

## 四、综合场景题

### 17. 用户点击“提交工单”，你会如何设计处理流程？

参考答案：

1. 从 TextBox、ComboBox、RadioButton、CheckBox 和 DatePicker 获取输入。
2. 校验必填项和数据格式。
3. 校验失败时给出明确提示，并定位到对应输入控件。
4. 校验通过后组装工单对象。
5. 将对象加入数据集合。
6. 更新状态提示，并根据需要清空表单。

本课示例在 SubmitButton_Click 中完成了基本流程。

### 18. DataGrid 中新增了一条数据，为什么界面能够自动出现新行？

参考答案：

本课使用 ObservableCollection 作为 ItemsSource。调用 Add 时，集合会发出 CollectionChanged 通知，DataGrid 收到通知后更新显示。

如果改用普通 List<T>，添加元素后通常需要重新设置 ItemsSource 或刷新视图，不能依赖集合自动通知。

### 19. 一个页面有 20 个按钮，是否需要写 20 个事件处理方法？

参考答案：

不一定。

如果多个按钮执行相同逻辑，可以共用事件处理方法，通过 sender 判断触发控件；如果每个按钮业务不同，则应该按职责拆分。不要为了减少方法数量而把所有逻辑堆到一个巨大方法里。

## 五、学习检查

能够不看答案讲清楚以下问题，说明本课核心知识已经掌握：

- [ ] x:Name 和 Content 的区别。
- [ ] XAML 中 Click 属性如何关联 C# 方法。
- [ ] sender 和 e 的含义。
- [ ] TextChanged 与 SelectionChanged 的区别。
- [ ] CheckBox 与 RadioButton 的区别。
- [ ] DataGrid.ItemsSource 的作用。
- [ ] List<T> 与 ObservableCollection<T> 的区别。
- [ ] WPF 冒泡事件和隧道事件的区别。
