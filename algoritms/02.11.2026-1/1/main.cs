using System;

class Calculator
{
    // два числа
    public int Add(int a, int b)
    {
        return a + b;
    }

    // три числа
    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }
}

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();
        Console.WriteLine(calc.Add(2, 3));
        Console.WriteLine(calc.Add(2, 3, 4));
    }
}
