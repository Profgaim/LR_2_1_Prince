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
        bool isSet = true;
        
        foreach (int num in arr)
        {
            if (uniqueElements.Contains(num))
            {
                isSet = false;
                break;
            }
            uniqueElements.Add(num);
        }
        
        Console.WriteLine($"Массив {(isSet ? "образует" : "не образует")} множество (все элементы уникальны)");
    }
}