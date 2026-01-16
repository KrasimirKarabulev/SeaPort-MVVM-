using SeaportExtended.Helpers;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UI.Components;
using Microsoft.Extensions.Logging;


namespace UI.Components;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();


        var logger = LoggerHelper.GetLogger("UI"); // добавено за тест
        logger.LogInformation("User logged in"); // добавено за тест
    }
    private void ShowUsers(object sender, RoutedEventArgs e)
    {
        contentArea.Content = new UsersList();
    }

    private void ShowShips(object sender, RoutedEventArgs e)
    {
        contentArea.Content = new ShipList();
    }

    private void ShowEmployees(object sender, RoutedEventArgs e)
    {
        contentArea.Content = new ShipEmployeeList();
    }

    private void ShowSlots(object sender, RoutedEventArgs e)
    {
        contentArea.Content = new SlotList();
    }
    private void ViewLogs_Click(object sender, RoutedEventArgs e)
    {
        var logWindow = new LoggerWindow();
        logWindow.ShowDialog();
    }
}