using CommunityToolkit.Mvvm.ComponentModel;

namespace LearningAvalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public TemperatureConverterViewModel TemperatureConverter { get; }
    public BasicCalculatorViewModel BasicCalculator { get; }

    public MainViewModel()
    {
        TemperatureConverter = new TemperatureConverterViewModel();
        BasicCalculator = new BasicCalculatorViewModel();
    }
}