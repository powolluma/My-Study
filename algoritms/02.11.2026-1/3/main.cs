using System;

class ShapeCalculator
{
    // квадрат
    public int Area(int a)
    {
        return a * a;
    }

    // прямоугольник
    public int Area(int a, int b)
    {
        return a * b;
    }

    // круг
    public double Area(double r)
    {
        return 3.14159 * r * r;
    }
}

class Program
{
    static void Main()
    {
        ShapeCalculator calc = new ShapeCalculator();
        Console.WriteLine("Квадрат: " + calc.Area(5));
        Console.WriteLine("Прямоугольник: " + calc.Area(4, 6));
        Console.WriteLine("Круг: " + calc.Area(2.0));
    }
}
