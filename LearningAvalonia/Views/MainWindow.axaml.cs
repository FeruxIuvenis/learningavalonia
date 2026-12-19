using Avalonia.Controls;
using LearningAvalonia.ViewModels;

namespace LearningAvalonia.Views;

public partial class MainWindow : Window
{
    private decimal CelciusValue = 0;
    private decimal FarenheitValue = 0;
    
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MainViewModel();
    }
}