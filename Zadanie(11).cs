using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество элементов первого множества: ");
        int n1 = int.Parse(Console.ReadLine());
        int[] arr1 = new int[n1];
        
        Console.WriteLine("Введите элементы первого множества:");
        for (int i = 0; i < n1; i++)
        {
            arr1[i] = int.Parse(Console.ReadLine());
        }
        
        Console.Write("\nВведите количество элементов второго множества: ");
        int n2 = int.Parse(Console.ReadLine());
        int[] arr2 = new int[n2];
        
        Console.WriteLine("Введите элементы второго множества:");
        for (int i = 0; i < n2; i++)
        {
            arr2[i] = int.Parse(Console.ReadLine());
        }
        
        HashSet<int> set1 = new HashSet<int>(arr1);
        HashSet<int> set2 = new HashSet<int>(arr2);
        
        bool areEqual = set1.SetEquals(set2);
        
        Console.WriteLine($"\nМножества {(areEqual ? "равны" : "не равны")}");
        
        if (!areEqual)
        {
            Console.WriteLine("\nЭлементы, которые есть в первом, но нет во втором:");
            foreach (int num in set1)
            {
                if (!set2.Contains(num))
                    Console.Write(num + " ");
            }
            
            Console.WriteLine("\nЭлементы, которые есть во втором, но нет в первом:");
            foreach (int num in set2)
            {
                if (!set1.Contains(num))
                    Console.Write(num + " ");
            }
            Console.WriteLine();
        }
    }
}