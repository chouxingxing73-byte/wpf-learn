using System.Windows;

namespace WpfLesson01;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var deviceName = DeviceNameTextBox.Text.Trim();
        var deviceCode = DeviceCodeTextBox.Text.Trim();
        var location = LocationTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(deviceName))
        {
            MessageBox.Show(
                "请输入设备名称。",
                "提示",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            DeviceNameTextBox.Focus();
            return;
        }

        StatusTextBlock.Text =
            $"已保存设备：{deviceName}，编号：{deviceCode}，位置：{location}";
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        DeviceNameTextBox.Clear();
        DeviceCodeTextBox.Clear();
        LocationTextBox.Clear();

        StatusTextBlock.Text = "输入内容已清空。";
        DeviceNameTextBox.Focus();
    }
}
