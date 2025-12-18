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
        
        Dictionary<int, int> frequency = new Dictionary<int, int>();
        
        foreach (int num in arr)
        {
            if (frequency.ContainsKey(num))
                frequency[num]++;
            else
                frequency[num] = 1;
        }
        
        int maxFrequency = 0;
        int mostFrequent = arr[0];
        
        foreach (var pair in frequency)
        {
            if (pair.Value > maxFrequency)
            {
                maxFrequency = pair.Value;
                mostFrequent = pair.Key;
            }
        }
        
        Console.WriteLine($"Наиболее часто встречающийся элемент: {mostFrequent}");
        Console.WriteLine($"Он встречается {maxFrequency} раз(а)");
    }
}