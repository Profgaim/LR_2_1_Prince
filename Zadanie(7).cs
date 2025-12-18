using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество элементов массива: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        
        Console.WriteLine("Введите элементы массива:");
        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
        
        HashSet<int> uniqueElements = new HashSet<int>();
        
        foreach (int num in arr)
        {
            uniqueElements.Add(num);
        }
        
        Console.WriteLine($"Количество различных элементов: {uniqueElements.Count}");
    }
}