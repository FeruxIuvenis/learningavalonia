namespace LearningAvalonia.Models;

public class MainModel
{
    public TemperatureConverterModel TemperatureConverter { get; } = new();
    public BasicCalculatorModel BasicCalculator { get; } = new();
    public QuadraticFormulaModel QuadraticFormula { get; } = new();
}