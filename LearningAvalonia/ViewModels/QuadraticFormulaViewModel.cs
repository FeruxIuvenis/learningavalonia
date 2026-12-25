using System;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LearningAvalonia.Models;

namespace LearningAvalonia.ViewModels;

public partial class QuadraticFormulaViewModel : ViewModelBase
{
    private readonly QuadraticFormulaModel _model;

    [ObservableProperty]
    private string _a = "0";

    [ObservableProperty]
    private string _b = "0";

    [ObservableProperty]
    private string _c = "0";

    [ObservableProperty]
    private string _result = string.Empty;

    public QuadraticFormulaViewModel(QuadraticFormulaModel model)
    {
        _model = model;
    }

    [RelayCommand]
    private void Calculate()
    {
        if (!double.TryParse(A, NumberStyles.Float,
                CultureInfo.CurrentCulture, out double a) ||
            !double.TryParse(B, NumberStyles.Float,
                CultureInfo.CurrentCulture, out double b) ||
            !double.TryParse(C, NumberStyles.Float,
                CultureInfo.CurrentCulture, out double c))
        {
            Result = "Please enter valid numbers.";
            return;
        }

        if (a == 0)
        {
            Result = "'a' cannot be zero.";
            return;
        }

        var (x1, x2) = QuadraticFormulaModel.SolveQuadratic(a, b, c);

        if (x1 is null)
        {
            Result = "No real roots exist.";
            return;
        }

        Result = $"x1 = {x1}, x2 = {x2}";
    }
}