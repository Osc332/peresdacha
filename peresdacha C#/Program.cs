using System;
using System.Collections.Generic;

public class Helper<T> where T : IComparable
{
    private List<T> data = new List<T>();

    public void Add(T item)
    {
        data.Add(item);
    }

    public T GetMax(T external)
    {
        T max = external;
        foreach (var item in data)
        {
            if (item.CompareTo(max) > 0)
                max = item;
        }
        return max;
    }

    public void ShowName()
    {
        Console.WriteLine("Type Name: " + typeof(T).Name);
    }
}

class Program
{
    static void Main()
    {
        var numbers = new Helper<int>();
        numbers.Add(10);
        numbers.Add(50);
        numbers.Add(5);

        int result = numbers.GetMax(25);
        Console.WriteLine("Max value: " + result);   // Max value: 50

        var texts = new Helper<string>();
        texts.ShowName();                             // Type Name: String

        Console.ReadKey();
    }
}