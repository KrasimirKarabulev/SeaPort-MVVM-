using System.Collections.Generic;
using System.Windows;
using Microsoft.Extensions.Logging;
using SeaportExtended.Helpers;
using SeaportExtended.Loggers;

namespace UI.Components;

public partial class LoggerWindow : Window
{
    public LoggerWindow()
    {
        InitializeComponent();
        var logger = LoggerProvider.GlobalLogger;
        if (logger != null)
        {
            LogList.DataContext = logger.GetLogMessages();
        }
        else
        {
            MessageBox.Show("Logger not available.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void LogList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (LogList.SelectedItem is string message)
        {
            MessageBox.Show(message, "Log Detail", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
