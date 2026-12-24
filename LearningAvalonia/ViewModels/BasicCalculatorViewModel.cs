using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LearningAvalonia.Models;

namespace LearningAvalonia.ViewModels;

public partial class BasicCalculatorViewModel : ViewModelBase
{
    private readonly BasicCalculatorModel _model;
    private decimal? _left;
    private Operation _operation;
    private bool _startNewNumber = true;

    [ObservableProperty]
    public partial string Display { get; set; } = "0";

    public BasicCalculatorViewModel(BasicCalculatorModel model)
    {
        _model = model;
    }

    [RelayCommand]
    private void Digit(string digit)
    {
        Display = _startNewNumber || Display == "0" ? digit : Display + digit;
        _startNewNumber = false;
    }

    [RelayCommand]
    private void ChooseOperation(Operation operation)
    {
        if (!decimal.TryParse(Display, out var value)) return;

        _left = value;
        _operation = operation;
        _startNewNumber = true;
    }

    [RelayCommand]
    private void Calculate()
    {
        if (_left is not decimal left || !decimal.TryParse(Display, out var right)) return;

        Display = _model.Calculate(left, right, _operation)?.ToString() ?? "Cannot divide by zero";
        _left = null;
        _startNewNumber = true;
    }

    [RelayCommand]
    private void Clear()
    {
        Display = string.Empty;
        _left = null;
        _startNewNumber = true;
    }
}