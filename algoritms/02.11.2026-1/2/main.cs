using System;
using System.Collections.Generic;

class Describer
{
    // целое
    public string Describe(int x)
    {
        return "Целое число: " + x;
    }

    // строка
    public string Describe(string x)
    {
        return "Строка: " + x;
    }

    // список
    public string Describe(List<int> x)
    {
        return "Список из " + x.Count + " элементов";
    }
}

class Program
{
    static void Main()
    {
        Describer d = new Describer();
        Console.WriteLine(d.Describe(42));
        Console.WriteLine(d.Describe("привет"));
        Console.WriteLine(d.Describe(new List<int> { 1, 2, 3 }));
    }
}
