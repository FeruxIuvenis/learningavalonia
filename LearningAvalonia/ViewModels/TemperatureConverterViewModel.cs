using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using LearningAvalonia.Models;

namespace LearningAvalonia.ViewModels;

public partial class TemperatureConverterViewModel : ViewModelBase
{
    private readonly TemperatureConverterModel _model;

    [ObservableProperty]
    public partial string Celcius { get; set; } = "0";

    [ObservableProperty]
    public partial string Farenheit { get; set; } = "32";

    public TemperatureConverterViewModel(TemperatureConverterModel model)
    {
        _model = model;
    }

    partial void OnCelciusChanged(string value)
    {
        if (decimal.TryParse(value, NumberStyles.Number,
                CultureInfo.CurrentCulture, out var celsius))
        {
            decimal fahrenheit = _model.ToFahrenheit(celsius);
            Farenheit = fahrenheit.ToString("0.##", CultureInfo.CurrentCulture);
        }
        else
        {
            Farenheit = "";
        }
    }
}