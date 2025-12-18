using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите количество спортсменов: ");
        int n = int.Parse(Console.ReadLine());
        double[] times = new double[n];
        
        Console.WriteLine("Введите результаты забега (в секундах):");
        for (int i = 0; i < n; i++)
        {
            times[i] = double.Parse(Console.ReadLine());
        }
        
        // Копируем массив для сортировки
        double[] sortedTimes = (double[])times.Clone();
        Array.Sort(sortedTimes);
        
        Console.WriteLine("\nКоманда из 4 лучших спортсменов:");
        for (int i = 0; i < Math.Min(4, n); i++)
        {
            Console.WriteLine($"{i + 1}. {sortedTimes[i]} сек.");
        }
        
        // Альтернативно: находим индексы лучших в исходном массиве
        Console.WriteLine("\nИндексы лучших спортсменов в исходном массиве:");
        for (int i = 0; i < Math.Min(4, n); i++)
        {
            int index = Array.IndexOf(times, sortedTimes[i]);
            Console.WriteLine($"Спортсмен #{index + 1}: {sortedTimes[i]} сек.");
        }
    }
}