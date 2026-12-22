using System;

namespace LearningAvalonia.Models;

public enum Operation { Add, Subtract, Multiply, Divide }

public class BasicCalculatorModel
{
    // null means there is no valid result (divide by zero)
    public decimal? Calculate(decimal left, decimal right, Operation op) => op switch
    {
        Operation.Add => left + right,
        Operation.Subtract => left - right,
        Operation.Multiply => left * right,
        Operation.Divide => right == 0 ? null : left / right,
        _ => throw new ArgumentOutOfRangeException(nameof(op))
    };
}