using CommunityToolkit.Mvvm.ComponentModel;
using System.Globalization;

namespace LearningAvalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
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