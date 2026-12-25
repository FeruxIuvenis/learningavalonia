using CommunityToolkit.Mvvm.ComponentModel;
using LearningAvalonia.Models;

namespace LearningAvalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public TemperatureConverterViewModel TemperatureConverter { get; }
    public BasicCalculatorViewModel BasicCalculator { get; }
    public QuadraticFormulaViewModel QuadraticFormula { get; }

    public MainViewModel()
    {
        var model = new MainModel();
        TemperatureConverter = new TemperatureConverterViewModel(model.TemperatureConverter);
        BasicCalculator = new BasicCalculatorViewModel(model.BasicCalculator);
        QuadraticFormula = new QuadraticFormulaViewModel(model.QuadraticFormula);
    }
}