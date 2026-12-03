# 第 2 课面试题：WPF 布局系统

建议先遮住参考答案，自己口头回答。回答时尽量结合本课设备监控中心案例。

## 1. WPF 中常见的布局容器有哪些？

**参考答案：**

常见布局容器包括 Grid、StackPanel、DockPanel、WrapPanel 和 UniformGrid。Grid 适合行列布局；StackPanel 适合单方向排列；DockPanel 适合边缘停靠；WrapPanel 会自动换行；UniformGrid 会把区域平均划分成相同大小的单元格。

## 2. Grid 和 StackPanel 有什么区别？

**参考答案：**

Grid 通过行和列组织子元素，可以控制不同区域的尺寸和位置，适合复杂页面。StackPanel 按水平或垂直方向依次排列子元素，适合简单列表或按钮组。表单和管理后台通常优先考虑 Grid。

## 3. Grid 中 Auto、* 和固定数值分别代表什么？

**参考答案：**

- Auto：根据内容需要决定行高或列宽。
- 固定数值：使用指定的 WPF 设备无关单位。
- *：分配剩余可用空间。
- 2*：按星号比例分配剩余空间，两个星号列中 2* 通常获得另一个 * 列两倍的空间。

## 4. Grid 中的 2* 和 * 有什么区别？

**参考答案：**

它们都是按比例分配剩余空间。假设两列分别为 2* 和 *，在其他条件相同的情况下，第一列分配到的剩余空间约为第二列的两倍。

## 5. Grid.Row 和 Grid.Column 是什么？

**参考答案：**

它们是 Grid 提供的附加属性，用于告诉父级 Grid 子控件应该放在哪一行、哪一列。行列索引从 0 开始。Grid.RowSpan 和 Grid.ColumnSpan 可以让控件跨越多行或多列。

## 6. Grid.RowDefinitions 和 Grid.ColumnDefinitions 有什么作用？

**参考答案：**

它们分别定义 Grid 的行集合和列集合。每个 RowDefinition 定义一行的高度，每个 ColumnDefinition 定义一列的宽度。可以使用 Auto、固定值或星号尺寸。

## 7. DockPanel 的 LastChildFill 有什么作用？

**参考答案：**

LastChildFill 控制最后一个子元素是否填满剩余空间，默认值为 True。常见用法是让顶部标题栏、底部状态栏、左侧导航先停靠，最后一个内容区域自动占满剩余空间。

## 8. StackPanel 的 Orientation 有什么作用？

**参考答案：**

Orientation 用于指定子元素排列方向。Vertical 表示垂直排列，Horizontal 表示水平排列，默认是 Vertical。

## 9. StackPanel 和 WrapPanel 有什么区别？

**参考答案：**

StackPanel 沿一个方向连续排列子元素，不会因为当前行空间不足而自动换到下一行。WrapPanel 会在空间不足时自动换行或换列，适合标签、缩略图和快捷入口。

## 10. UniformGrid 适合什么场景？

**参考答案：**

UniformGrid 会把区域平均划分为大小相同的单元格，适合统计卡片、快捷入口等等分布局。如果不同列需要不同宽度，应该使用普通 Grid。

## 11. Margin 和 Padding 有什么区别？

**参考答案：**

Margin 是控件外部的间距，影响控件与周围元素之间的距离；Padding 是控件内部内容与边缘之间的留白。例如 Border.Padding 会让内部内容与边框保持距离。

## 12. Border 和 Grid 有什么区别？

**参考答案：**

Grid 是 Panel 类型的布局容器，可以包含多个子元素，并通过行列安排它们的位置。Border 主要用于设置背景、边框、圆角和内边距，只能直接包含一个子元素。如果 Border 里面需要放多个控件，通常再嵌套一个 Grid 或 StackPanel。

## 13. HorizontalAlignment 和 VerticalAlignment 分别控制什么？

**参考答案：**

HorizontalAlignment 控制控件在水平方向的对齐方式，VerticalAlignment 控制垂直方向的对齐方式。常见值包括 Left、Center、Right、Top、Bottom 和 Stretch。

## 14. 为什么实际项目中经常使用 Grid？

**参考答案：**

因为业务界面通常包含标题、表单、列表、工具栏和状态栏等多个区域。Grid 可以同时定义行列，并支持 Auto、固定值和星号比例，能更精确地控制空间分配。也可以嵌套 StackPanel、DockPanel 等容器完成局部布局。

## 15. WPF 的布局大致经历什么过程？

**参考答案：**

WPF 布局主要涉及 Measure 和 Arrange 两个阶段：

1. Measure：父容器向子元素提供可用尺寸约束，子元素计算自己需要的大小。
2. Arrange：父容器根据测量结果和自身布局规则，确定子元素最终的位置和大小。

布局属性变化可能触发布局重新计算，因此不建议在高频场景中无意义地反复改变大量控件的布局属性。

## 16. 为什么不建议所有控件都使用 Canvas 或固定坐标摆放？

**参考答案：**

Canvas 适合需要精确坐标定位的场景，但普通业务页面如果大量依赖固定坐标，窗口大小、字体、DPI 或内容变化时容易出现重叠和空白。Grid、StackPanel 等布局容器能根据可用空间和内容参与布局，更适合常规桌面业务界面。

---

## 自测评分

- 13～16 题能清楚回答：布局基础掌握较好。
- 9～12 题能回答：建议重新运行案例并修改布局参数。
- 少于 9 题：重新阅读 README，重点练习 Grid 的尺寸规则和行列定义。

重点不是背答案，而是能打开案例，指出每个布局容器负责安排哪一块区域。
