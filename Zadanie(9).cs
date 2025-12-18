using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество элементов первого массива: ");
        int n1 = int.Parse(Console.ReadLine());
        int[] arr1 = new int[n1];
        
        Console.WriteLine("Введите элементы первого массива:");
        for (int i = 0; i < n1; i++)
        {
            arr1[i] = int.Parse(Console.ReadLine());
        }
        
        Console.Write("\nВведите количество элементов второго массива: ");
        int n2 = int.Parse(Console.ReadLine());
        int[] arr2 = new int[n2];
        
        Console.WriteLine("Введите элементы второго массива:");
        for (int i = 0; i < n2; i++)
        {
            arr2[i] = int.Parse(Console.ReadLine());
        }
        
        HashSet<int> set2 = new HashSet<int>(arr2);
        int commonCount = 0;
        
        foreach (int num in arr1)
        {
            if (set2.Contains(num))
                commonCount++;
        }
        
        Console.WriteLine($"\nКоличество элементов первого массива, содержащихся во втором: {commonCount}");
    }
}