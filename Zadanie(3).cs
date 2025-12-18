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
        
        int maxLength = 0;
        int startIndex = 0;
        
        // Проверяем все возможные подпоследовательности
        for (int i = 0; i < n; i++)
        {
            for (int j = i; j < n; j++)
            {
                if (IsSymmetric(arr, i, j))
                {
                    int length = j - i + 1;
                    if (length > maxLength)
                    {
                        maxLength = length;
                        startIndex = i;
                    }
                }
            }
        }
        
        Console.WriteLine($"Наибольшая симметричная подпоследовательность (длина {maxLength}):");
        for (int i = startIndex; i < startIndex + maxLength; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }
    
    static bool IsSymmetric(int[] arr, int start, int end)
    {
        while (start < end)
        {
            if (arr[start] != arr[end])
                return false;
            start++;
            end--;
        }
        return true;
    }
}