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
        
        // Динамическое программирование: LIS
        int[] dp = new int[n];
        int maxLength = 0;
        
        for (int i = 0; i < n; i++)
        {
            dp[i] = 1;
            for (int j = 0; j < i; j++)
            {
                if (arr[i] > arr[j] && dp[j] + 1 > dp[i])
                {
                    dp[i] = dp[j] + 1;
                }
            }
            if (dp[i] > maxLength)
            {
                maxLength = dp[i];
            }
        }
        
        Console.WriteLine($"Длина наибольшей возрастающей подпоследовательности: {maxLength}");
        
        // Восстановление подпоследовательности
        int[] lis = new int[maxLength];
        int current = maxLength;
        
        for (int i = n - 1; i >= 0 && current > 0; i--)
        {
            if (dp[i] == current)
            {
                lis[current - 1] = arr[i];
                current--;
            }
        }
        
        Console.WriteLine("Одна из таких подпоследовательностей:");
        foreach (int num in lis)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
    }
}