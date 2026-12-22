using LearningAvalonia.Models;

namespace LearningAvalonia.ViewModels;

public partial class BasicCalculatorViewModel : ViewModelBase
{
    private readonly BasicCalculatorModel _model;
    
    public BasicCalculatorViewModel(BasicCalculatorModel model)
    {
        _model = model;
    }
}