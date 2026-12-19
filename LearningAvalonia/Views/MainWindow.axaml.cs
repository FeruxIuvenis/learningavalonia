using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace LearningAvalonia.Views;

public partial class MainWindow : Window
{
    private decimal CelciusValue = 0;
    private decimal FarenheitValue = 0;
    
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        CelciusValue = decimal.TryParse(CelciusInput.Text,  out var value) ? value : 0;
        FarenheitValue = CelciusValue * 9 / 5 + 32;
        FarenheitOutput.Text = FarenheitValue.ToString("0.##");
    }

    private void Text_Changed(object? sender, TextChangedEventArgs e)
    {
        CelciusValue = decimal.TryParse(CelciusInput.Text,  out var value) ? value : 0;
        FarenheitValue = CelciusValue * 9 / 5 + 32;
        FarenheitOutput.Text = FarenheitValue.ToString("0.##");
    }
}