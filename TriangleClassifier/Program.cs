// Program.cs
//comment

using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length != 3)
        {
            Console.WriteLine("Usage: dotnet run <a> <b> <c>");
            Console.WriteLine("Example: dotnet run 3 4 5");
            return;
        }

        if (!TryParse(args[0], out double a) ||
            !TryParse(args[1], out double b) ||
            !TryParse(args[2], out double c))
        {
            Console.WriteLine("Invalid: could not parse numbers.");
            return;
        }

        Console.WriteLine(ClassifyTriangle(a, b, c));
    }

    static bool TryParse(string s, out double value)
    {
        return double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands,
            CultureInfo.InvariantCulture, out value)
            || double.TryParse(s, out value);
    }

    public static string ClassifyTriangle(double a, double b, double c)
    {
        var sides = new double[] { a, b, c };
        Array.Sort(sides);
        double x = sides[0], y = sides[1], z = sides[2];

        if (x <= 0 || y <= 0 || z <= 0)
            return "Invalid: sides must be positive";
        if (x + y <= z)
            return "Invalid: triangle inequality violated";

        const double eps = 1e-9;
        bool xyEq = Math.Abs(x - y) <= eps;
        bool yzEq = Math.Abs(y - z) <= eps;
        bool xzEq = Math.Abs(x - z) <= eps;

        string sideType =
            (xyEq && yzEq) ? "equilateral" :
            (xyEq || yzEq || xzEq) ? "isosceles" : "scalene";

        double lhs = z * z;
        double rhs = x * x + y * y;

        string angleType =
            Math.Abs(lhs - rhs) <= eps ? "right" :
            (lhs < rhs ? "acute" : "obtuse");

        return $"{angleType}, {sideType}";
    }
}
