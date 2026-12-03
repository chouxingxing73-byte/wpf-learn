# 第 2 课：WPF 布局系统

> 学习目标：理解 WPF 如何安排控件的位置和大小，熟练使用 Grid、StackPanel、DockPanel，并认识 WrapPanel、UniformGrid。

## 1. 本课完成后，你应该能够

- 根据界面结构选择合适的布局容器，而不是随意堆叠控件。
- 使用 Grid 的行、列、跨行和跨列组织复杂界面。
- 解释 Auto、固定尺寸、* 和 2* 的区别。
- 使用 StackPanel 实现水平或垂直排列。
- 使用 DockPanel 实现顶部、底部、左侧、右侧停靠。
- 理解 WrapPanel 和 UniformGrid 的适用场景。
- 区分 Margin、Padding、对齐方式。
- 能够看懂本课的设备监控中心布局案例。

## 2. 先理解：布局容器是什么

可以把布局容器理解成一个负责安排孩子位置的“房间”：

- Grid：把房间划分成行和列，每个控件可以放进指定的格子。
- StackPanel：让孩子从上到下或从左到右排成一队。
- DockPanel：让孩子贴着房间的上、下、左、右边缘停靠。
- WrapPanel：一行放不下时自动换到下一行。
- UniformGrid：把空间切成大小相同的格子。

WPF 的布局容器通常继承自 Panel。容器负责测量子元素需要的空间，并在布局阶段安排它们的位置和大小。实际项目中可以嵌套使用不同的布局容器。

## 3. Grid：最常用的网格布局

Grid 可以把区域划分为多行、多列，适合表单、管理后台、设备监控界面等结构相对复杂的页面。

### 3.1 定义行和列

~~~xml
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto"/>
        <RowDefinition Height="*"/>
        <RowDefinition Height="60"/>
    </Grid.RowDefinitions>

    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="200"/>
        <ColumnDefinition Width="*"/>
    </Grid.ColumnDefinitions>
</Grid>
~~~

这段代码定义了：

- 三行：第一行根据内容决定高度；第二行占用剩余高度；第三行固定为 60。
- 两列：第一列固定宽度 200；第二列占用剩余宽度。

### 3.2 Auto、固定尺寸和星号尺寸

| 写法 | 含义 | 常见用途 |
|---|---|---|
| Auto | 根据内容需要决定大小 | 标题栏、按钮行 |
| 200 | 固定为 200 个 WPF 设备无关单位 | 固定宽度导航栏 |
| * | 分配剩余空间 | 主内容区域 |
| 2* | 按比例分配剩余空间 | 两列按 2:1 分配 |

例如：

~~~xml
<Grid.ColumnDefinitions>
    <ColumnDefinition Width="2*"/>
    <ColumnDefinition Width="*"/>
</Grid.ColumnDefinitions>
~~~

如果两列都参与剩余空间分配，第一列会获得第二列约两倍的空间。注意：星号不是屏幕像素，而是剩余空间的比例。

WPF 的尺寸单位通常是 DIP（Device Independent Pixel，设备无关单位），不是简单地等于物理屏幕像素。

### 3.3 把控件放入指定单元格

~~~xml
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto"/>
        <RowDefinition Height="*"/>
    </Grid.RowDefinitions>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="180"/>
        <ColumnDefinition Width="*"/>
    </Grid.ColumnDefinitions>

    <TextBlock Grid.Row="0"
               Grid.Column="0"
               Text="设备名称"/>

    <TextBox Grid.Row="0"
             Grid.Column="1"/>

    <Border Grid.Row="1"
            Grid.Column="0"
            Grid.ColumnSpan="2"
            Background="White"/>
</Grid>
~~~

- Grid.Row：指定控件位于第几行，从 0 开始。
- Grid.Column：指定控件位于第几列，从 0 开始。
- Grid.ColumnSpan：横向跨越几列。
- Grid.RowSpan：纵向跨越几行。

这些属性属于附加属性。它们由 Grid 提供，写在子控件上，用来告诉父级 Grid 如何安排该控件。

## 4. StackPanel：按方向依次排列

StackPanel 适合简单的横向或纵向排列。

### 4.1 垂直排列

~~~xml
<StackPanel Orientation="Vertical">
    <TextBlock Text="设备名称"/>
    <TextBox/>
    <TextBlock Text="设备编号"/>
    <TextBox/>
    <Button Content="保存"/>
</StackPanel>
~~~

Orientation 为 Vertical 时，子元素从上到下排列，也是默认方向。

### 4.2 水平排列

~~~xml
<StackPanel Orientation="Horizontal">
    <Button Content="新增"/>
    <Button Content="编辑"/>
    <Button Content="删除"/>
</StackPanel>
~~~

Orientation 为 Horizontal 时，子元素从左到右排列。

注意：StackPanel 不会像 WrapPanel 那样自动换行。内容过多时，可能超出可用区域；复杂表单不要为了省事全部使用 StackPanel。

## 5. DockPanel：停靠布局

DockPanel 适合窗口外框，例如顶部标题栏、左侧菜单、底部状态栏和中间工作区。

~~~xml
<DockPanel LastChildFill="True">
    <Border DockPanel.Dock="Top" Height="60">
        <TextBlock Text="顶部标题栏"/>
    </Border>

    <Border DockPanel.Dock="Bottom" Height="35">
        <TextBlock Text="底部状态栏"/>
    </Border>

    <Border DockPanel.Dock="Left" Width="180">
        <TextBlock Text="左侧菜单"/>
    </Border>

    <Grid>
        <TextBlock Text="中间内容区域"/>
    </Grid>
</DockPanel>
~~~

- DockPanel.Dock 可以指定子元素停靠在 Top、Bottom、Left 或 Right。
- LastChildFill 默认为 True，最后一个子元素会填满剩余空间。
- DockPanel 很适合窗口外框；内部复杂区域通常再使用 Grid。

## 6. WrapPanel：自动换行排列

WrapPanel 会按照方向依次排列子元素，当前行或列空间不足时自动换到下一行或列。

~~~xml
<WrapPanel>
    <Button Content="设备 A" Width="100"/>
    <Button Content="设备 B" Width="100"/>
    <Button Content="设备 C" Width="100"/>
    <Button Content="设备 D" Width="100"/>
    <Button Content="设备 E" Width="100"/>
</WrapPanel>
~~~

适合标签、快捷入口、图片缩略图等需要自动换行的内容。

## 7. UniformGrid：均分网格

UniformGrid 会将可用区域划分为大小相同的单元格，子元素依次填入。

~~~xml
<UniformGrid Columns="3">
    <Border Background="AliceBlue">
        <TextBlock Text="设备总数"/>
    </Border>
    <Border Background="Lavender">
        <TextBlock Text="在线设备"/>
    </Border>
    <Border Background="Honeydew">
        <TextBlock Text="异常设备"/>
    </Border>
</UniformGrid>
~~~

适合统计卡片、快捷入口等每个区域大小相同的场景。如果每一列需要不同宽度，使用 Grid 更合适。

## 8. Margin、Padding 和对齐方式

### 8.1 Margin：控件外侧的间距

~~~xml
<Button Content="保存" Margin="8,0,0,0"/>
~~~

Margin 的顺序是：

~~~text
左, 上, 右, 下
~~~

- Margin="8"：四个方向都是 8。
- Margin="8,4"：左右为 8，上下为 4。
- Margin="8,4,2,0"：左 8、上 4、右 2、下 0。

### 8.2 Padding：控件内部的留白

~~~xml
<Border Background="White" Padding="20">
    <TextBlock Text="卡片内部的文字"/>
</Border>
~~~

Padding 控制内容与控件边缘之间的距离。可以简单记忆：

- Margin：控件和外部其他元素之间的距离。
- Padding：控件内部内容和边缘之间的距离。

### 8.3 对齐方式

~~~xml
<Button Content="保存"
        HorizontalAlignment="Right"
        VerticalAlignment="Center"/>
~~~

- HorizontalAlignment：水平方向 Left、Center、Right、Stretch。
- VerticalAlignment：垂直方向 Top、Center、Bottom、Stretch。
- Stretch 表示在父容器允许的范围内拉伸填充。

如果没有明确设置宽高，控件常会根据父容器和对齐方式参与布局。

## 9. Border 是布局容器吗？

Border 不是 Panel 类型的布局面板。它主要用于给一个子元素添加边框、背景、圆角和内边距。

~~~xml
<Border Background="White"
        BorderBrush="#E2E8F0"
        BorderThickness="1"
        CornerRadius="10"
        Padding="20">
    <Grid>
        <TextBlock Text="卡片内容"/>
    </Grid>
</Border>
~~~

Border 只能直接包含一个子元素。如果要放多个控件，可以在里面放一个 Grid 或 StackPanel，再把其他控件放进这个布局容器。

## 10. 本课代码案例：设备监控中心

当前目录包含一个独立的 WPF 项目：

| 文件 | 作用 |
|---|---|
| App.xaml | 配置应用程序启动窗口 |
| MainWindow.xaml | 使用多种布局容器搭建设备监控界面 |
| MainWindow.xaml.cs | 处理刷新按钮事件 |
| LayoutSystem.csproj | WPF 项目配置 |

### 运行步骤

1. 在 Windows 上使用 Visual Studio 2022 打开 LayoutSystem.csproj。
2. 确认已安装「.NET 桌面开发」工作负载。
3. 按 F5 运行。
4. 观察顶部标题栏、左侧导航、右侧内容和底部状态栏分别使用了什么布局方式。
5. 拖动窗口边缘改变大小，观察固定宽度区域和星号区域的变化。

也可以在 Windows 终端进入本目录执行：

~~~powershell
dotnet restore
dotnet run
~~~

### 建议按这个顺序读代码

1. 先看最外层 DockPanel，理解顶部、底部和中间区域如何分配。
2. 再看 Grid.ColumnDefinitions，理解左侧导航固定宽度、右侧内容占剩余空间。
3. 看 UniformGrid，理解三张统计卡片为什么能均分宽度。
4. 看设备列表中的 Grid，理解行列如何对齐。
5. 看右侧 WrapPanel，尝试缩小窗口观察标签是否换行。

## 11. 与 Ext JS 的概念对比

| Ext JS | WPF | 说明 |
|---|---|---|
| hbox / vbox | StackPanel | 横向或纵向排列 |
| table / column 类布局 | Grid | 行列布局 |
| border 布局思路 | DockPanel | 边缘停靠布局，概念相似但规则不同 |
| 自动换行的容器布局 | WrapPanel | 空间不足时换行 |
| 等分列布局 | UniformGrid | 每个单元格大小相同 |
| 组件外部间距 | Margin | 控件外侧留白 |
| 组件内部间距 | Padding | 内容与控件边缘之间的留白 |

不要把 Ext JS 的布局配置和 WPF 完全等同。WPF 的布局由 Panel 的测量和排列规则完成，控件会参与布局过程。

## 12. 本课练习任务

请在当前案例基础上完成以下练习：

- [ ] 把左侧导航宽度从 210 改成 240，观察右侧内容区域如何变化。
- [ ] 把右侧内容的两列比例从 2*:1* 改成 3*:2*。
- [ ] 在设备列表上方增加一个标题区域，使用 Auto 行。
- [ ] 在左侧导航中增加一个按钮，观察 StackPanel 的垂直排列。
- [ ] 在右侧说明区域增加 6 个标签，使用 WrapPanel 实现自动换行。
- [ ] 把三张统计卡片改为两列布局，理解 UniformGrid 的 Columns 属性。
- [ ] 分别修改一个控件的 Margin 和 Padding，观察视觉差异。
- [ ] 尝试仅使用 Grid 实现顶部、左侧、内容、底部四个区域。

### 自测标准

- 程序可以正常运行，调整窗口大小时没有明显布局错乱。
- 能解释 Grid 中 Auto、*、2* 的含义。
- 能说明 Grid 和 StackPanel 的主要区别。
- 能说明 DockPanel.LastChildFill 的作用。
- 能解释 Margin 和 Padding 的区别。
- 能根据界面需求选择合适的布局容器。

## 13. 面试题

请阅读同目录下的 InterviewQuestions.md。建议先自己回答，再查看参考答案。

## 下一课预告

第 3 课：常用控件与事件。学习 Button、TextBox、ComboBox、CheckBox、RadioButton、ListView、DataGrid，以及事件处理。
