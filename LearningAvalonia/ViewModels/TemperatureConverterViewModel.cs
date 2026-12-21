using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace LearningAvalonia.ViewModels;

public partial class TemperatureConverterViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Celcius { get; set; } = "0";

    [ObservableProperty]
    public partial string Farenheit { get; set; } = "32";

    partial void OnCelciusChanged(string value)
    {
        if (decimal.TryParse(value, NumberStyles.Number,
                CultureInfo.CurrentCulture, out var celsius))
        {
            decimal fahrenheit = celsius * 9 / 5 + 32;
            Farenheit = fahrenheit.ToString("0.##",
                CultureInfo.CurrentCulture);
        }
        else
        {
            Farenheit = "";
        }
    }
}