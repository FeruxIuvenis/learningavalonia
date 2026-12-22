namespace LearningAvalonia.Models;

public class TemperatureConverterModel
{
    public decimal ToFahrenheit(decimal celsius) => celsius * 9 / 5 + 32;
}