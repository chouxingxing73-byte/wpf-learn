using System.Windows;

namespace WpfLesson02;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        StatusTextBlock.Text = $"布局示例刷新时间：{DateTime.Now:HH:mm:ss}";
    }
}
