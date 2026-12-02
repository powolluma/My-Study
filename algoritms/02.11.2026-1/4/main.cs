using System;
using System.Collections.Generic;

class StringConcat
{
    // две строки
    public string Concat(string a, string b)
    {
        return a + b;
    }

    // с разделителем
    public string Concat(string a, string b, string separator)
    {
        return a + separator + b;
    }

    // список
    public string Concat(List<string> items)
    {
        string result = "";
        foreach (string s in items)
        {
            result += s;
        }
        return result;
    }
}

class Program
{
    static void Main()
    {
        StringConcat s = new StringConcat();
        Console.WriteLine(s.Concat("Привет", "Мир"));
        Console.WriteLine(s.Concat("Привет", "Мир", ", "));
        Console.WriteLine(s.Concat(new List<string> { "a", "b", "c" }));
    }
}
