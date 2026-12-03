using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace WpfLesson03;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<WorkOrderRow> _orders = new();
    private int _nextOrderNumber = 1;

    public MainWindow()
    {
        InitializeComponent();

        // ItemsSource 指定 DataGrid 要展示的数据集合。
        // ObservableCollection 在新增、删除项目时会通知界面更新。
        OrdersDataGrid.ItemsSource = _orders;

        PlannedDatePicker.SelectedDate = DateTime.Today;
        UpdateFormPreview();
    }

    private void DeviceNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateFormPreview();
    }

    private void DeviceTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateFormPreview();
    }

    private void PriorityRadioButton_Checked(object sender, RoutedEventArgs e)
    {
        UpdateFormPreview();
    }

    private void NeedShutdownCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        UpdateFormPreview();
    }

    private void DescriptionTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        DescriptionCountTextBlock.Text = $"{DescriptionTextBox.Text.Length}/200";
    }

    private void UpdateFormPreview()
    {
        if (DeviceNamePreviewTextBlock is null)
        {
            return;
        }

        DeviceNamePreviewTextBlock.Text =
            string.IsNullOrWhiteSpace(DeviceNameTextBox.Text)
                ? "未填写设备名称"
                : DeviceNameTextBox.Text.Trim();

        if (DeviceTypeComboBox.SelectedItem is ComboBoxItem selectedType)
        {
            DeviceTypePreviewTextBlock.Text = $"设备类型：{selectedType.Content}";
        }

        string priority =
            PriorityHighRadio.IsChecked == true ? "高" :
            PriorityLowRadio.IsChecked == true ? "低" : "普通";

        PriorityPreviewTextBlock.Text = $"优先级：{priority}";

        MaintenancePreviewTextBlock.Text =
            NeedShutdownCheckBox.IsChecked == true
                ? "维护方式：需要停机"
                : "维护方式：无需停机";
    }

    private void SubmitButton_Click(object sender, RoutedEventArgs e)
    {
        string deviceName = DeviceNameTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(deviceName))
        {
            MessageBox.Show(this, "请输入设备名称。", "表单校验",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            DeviceNameTextBox.Focus();
            return;
        }

        if (DeviceTypeComboBox.SelectedItem is not ComboBoxItem selectedType)
        {
            MessageBox.Show(this, "请选择设备类型。", "表单校验",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            DeviceTypeComboBox.Focus();
            return;
        }

        if (PlannedDatePicker.SelectedDate is not DateTime plannedDate)
        {
            MessageBox.Show(this, "请选择计划维护日期。", "表单校验",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            PlannedDatePicker.Focus();
            return;
        }

        string priority =
            PriorityHighRadio.IsChecked == true ? "高" :
            PriorityLowRadio.IsChecked == true ? "低" : "普通";

        var order = new WorkOrderRow
        {
            OrderNo = $"WO-{_nextOrderNumber:0000}",
            DeviceName = deviceName,
            DeviceType = selectedType.Content?.ToString() ?? "未指定",
            Priority = priority,
            MaintenanceType = NeedShutdownCheckBox.IsChecked == true ? "需要停机" : "无需停机",
            PlannedDate = plannedDate,
            Description = DescriptionTextBox.Text.Trim()
        };

        _nextOrderNumber++;
        _orders.Add(order);

        OrdersDataGrid.SelectedItem = order;
        OrdersDataGrid.ScrollIntoView(order);

        StatusTextBlock.Text = $"已创建工单 {order.OrderNo}，当前共 {_orders.Count} 条。";
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        DeviceNameTextBox.Clear();
        DeviceTypeComboBox.SelectedIndex = 0;
        PlannedDatePicker.SelectedDate = DateTime.Today;
        PriorityNormalRadio.IsChecked = true;
        NeedShutdownCheckBox.IsChecked = false;
        DescriptionTextBox.Clear();

        UpdateFormPreview();
        StatusTextBlock.Text = "表单已重置。";
        DeviceNameTextBox.Focus();
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersDataGrid.SelectedItem is not WorkOrderRow selectedOrder)
        {
            MessageBox.Show(this, "请先在表格中选择一条工单。", "删除提示",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _orders.Remove(selectedOrder);
        StatusTextBlock.Text = $"已删除工单 {selectedOrder.OrderNo}，当前共 {_orders.Count} 条。";
    }

    private void OrdersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (OrdersDataGrid.SelectedItem is not WorkOrderRow selectedOrder)
        {
            SelectedOrderTextBlock.Text = "尚未选择工单";
            return;
        }

        SelectedOrderTextBlock.Text =
            $"工单号：{selectedOrder.OrderNo}    设备：{selectedOrder.DeviceName}    " +
            $"优先级：{selectedOrder.Priority}    计划日期：{selectedOrder.PlannedDate:yyyy-MM-dd}";
    }

    private void OrdersDataGrid_AutoGeneratingColumn(
        object sender,
        DataGridAutoGeneratingColumnEventArgs e)
    {
        var headers = new Dictionary<string, string>
        {
            [nameof(WorkOrderRow.OrderNo)] = "工单编号",
            [nameof(WorkOrderRow.DeviceName)] = "设备名称",
            [nameof(WorkOrderRow.DeviceType)] = "设备类型",
            [nameof(WorkOrderRow.Priority)] = "优先级",
            [nameof(WorkOrderRow.MaintenanceType)] = "维护方式",
            [nameof(WorkOrderRow.PlannedDate)] = "计划日期",
            [nameof(WorkOrderRow.Description)] = "维护说明"
        };

        if (headers.TryGetValue(e.PropertyName, out string? header))
        {
            e.Column.Header = header;
        }

        e.Column.Width = e.PropertyName == nameof(WorkOrderRow.Description)
            ? new DataGridLength(2, DataGridLengthUnitType.Star)
            : new DataGridLength(1, DataGridLengthUnitType.Star);
    }
}

public class WorkOrderRow
{
    public string OrderNo { get; set; } = string.Empty;

    public string DeviceName { get; set; } = string.Empty;

    public string DeviceType { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public string MaintenanceType { get; set; } = string.Empty;

    public DateTime PlannedDate { get; set; }

    public string Description { get; set; } = string.Empty;
}
