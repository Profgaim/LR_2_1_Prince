using System;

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
        
        int maxLength = 1;
        int currentLength = 1;
        int startIndex = 0;
        int maxStartIndex = 0;
        
        for (int i = 1; i < n; i++)
        {
            if (arr[i] > arr[i - 1])
            {
                currentLength++;
                if (currentLength > maxLength)
                {
                    maxLength = currentLength;
                    maxStartIndex = startIndex;
                }
            }
            else
            {
                currentLength = 1;
                startIndex = i;
            }
        }
        
        Console.WriteLine($"Наибольшая возрастающая подпоследовательность (длина {maxLength}):");
        for (int i = maxStartIndex; i < maxStartIndex + maxLength; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }
}