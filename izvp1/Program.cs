using System;

class Program
{
    static void Main()
    {
        // Просимо користувача ввести кількість елементів
        Console.Write("Введіть кількість елементів у масиві: ");
        int n = int.Parse(Console.ReadLine());
        // Створюємо масив заданого розміру
        int[] arr = new int[n];
        // Заповнюємо масив з клавіатури
        Console.WriteLine("Введіть елементи масиву:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Елемент {i + 1}: ");
            arr[i] = int.Parse(Console.ReadLine());
        }
        // Логічна змінна для перевірки, чи масив зростає
        bool isIncreasing = true;

        // Перевіряємо кожну пару сусідніх елементів
        for (int i = 0; i < n - 1; i++)
        {
            // Якщо наступний елемент не більший за поточний — послідовність не зростає
            if (arr[i] >= arr[i + 1])
            {
                isIncreasing = false;
                break; // можна зупинити перевірку далі
            }
        }

        // Виводимо результат
        if (isIncreasing)
        {
            Console.WriteLine("Масив є строго зростаючою послідовністю.");
        }
        else
        {
            Console.WriteLine("Масив НЕ є строго зростаючою послідовністю.");
        }
    }
}