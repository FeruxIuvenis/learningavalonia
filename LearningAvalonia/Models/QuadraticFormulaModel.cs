using System;
using System.Threading.Tasks;

namespace LearningAvalonia.Models;

public class QuadraticFormulaModel
{
    private double d = 0.0f;
        
    public static (double? x1, double? x2) SolveQuadratic(
        double a, double b, double c)
    {
        if (a == 0)
            throw new ArgumentException("Variable 'a' cannot be zero.");

        double discriminant = b * b - 4 * a * c;

        if (discriminant < 0)
            return (null, null);

        double sqrtD = Math.Sqrt(discriminant);

        double x1 = (-b + sqrtD) / (2 * a);
        double x2 = (-b - sqrtD) / (2 * a);

        return (x1, x2);
    }
}