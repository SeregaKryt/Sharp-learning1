using System;

namespace HelloWorld;

class Program
{
    static void Main(string[] args)
    {
        // Задача 1
        Console.Write("Введите имя: ");
        string name = Console.ReadLine();
        Console.Write("Введите год рождения: ");
        int year = int.Parse(Console.ReadLine());
        int age = 2026 - year;
        Console.WriteLine($"Привет, {name}! Тебе примерно {age} лет.");

        // Задача 2
        Console.Write("Введите температуру в °C: ");
        double temp = double.Parse(Console.ReadLine());
        double ftemp = temp * 9.0 / 5.0 + 32.0;
        Console.WriteLine(ftemp);

        // Задача 3
        Console.Write("Введите целое число: ");
        int n = int.Parse(Console.ReadLine());

        if (n > 0)
            Console.WriteLine("положительное");
        else if (n < 0)
            Console.WriteLine("отрицательное");
        else
            Console.WriteLine("ноль");

        if (n % 2 == 0)
            Console.WriteLine("чётное");
        else
            Console.WriteLine("нечётное");

        // Задача 4 (исправлено: два независимых if вместо else if)
        Console.Write("Введите первое число: ");
        int n1 = int.Parse(Console.ReadLine());
        Console.Write("Введите второе число: ");
        int n2 = int.Parse(Console.ReadLine());
        Console.Write("Введите третье число: ");
        int n3 = int.Parse(Console.ReadLine());

        int max = n1;
        if (n2 > max)
            max = n2;
        if (n3 > max)
            max = n3;
        Console.WriteLine(max);

        // Задача 5 (исправлено: полная проверка високосного года)
        Console.Write("Введите год: ");
        int year2 = int.Parse(Console.ReadLine());

        if ((year2 % 4 == 0 && year2 % 100 != 0) || year2 % 400 == 0)
            Console.WriteLine("Високосный");
        else
            Console.WriteLine("Обычный");

        // Задача 6 (исправлено: скидка по границам, > 1500 → от 1501; > 5000 → от 5001)
        Console.Write("Введите сумму: ");
        double total = double.Parse(Console.ReadLine());
        double result = 0;

        if (total > 5000)
            result = total - total * 0.15;
        else if (total > 1500)
            result = total - total * 0.10;
        else
            result = total;

        Console.WriteLine(result);

        // Задача 7
        Console.WriteLine(7 / 2);    // прогноз: 3 | факт: 3
        Console.WriteLine(7 % 2);    // прогноз: 1 | факт: 1
        Console.WriteLine(1 / 3);    // прогноз: 0 | факт: 0
        Console.WriteLine(1 % 3);    // прогноз: 1 | факт: 1
        Console.WriteLine(10 % 10);  // прогноз: 0 | факт: 0
        Console.WriteLine(9 / 10);   // прогноз: 0 | факт: 0
        Console.WriteLine(9 % 10);   // прогноз: 9 | факт: 9

        // Задача 8 (имена переменных на английском)
        Console.Write("Введите трёхзначное число: ");
        int num = int.Parse(Console.ReadLine());

        int hundreds = num / 100;
        int tens = (num / 10) % 10;
        int ones = num % 10;

        int sumDigits = hundreds + tens + ones;
        int reversed = ones * 100 + tens * 10 + hundreds;

        Console.WriteLine(sumDigits);
        Console.WriteLine(reversed);

        // Задача 9
        Console.Write("Введите минуты: ");
        int minutes = int.Parse(Console.ReadLine());
        int hours = minutes / 60;
        int mins = minutes % 60;
        Console.WriteLine($"{hours} ч {mins} мин");

        // Задача 10
        Console.Write("Введите число: ");
        int n4 = int.Parse(Console.ReadLine());
        bool way1 = !(n4 < 10 || n4 > 99);
        bool way2 = n4 >= 10 && n4 <= 99;
        Console.WriteLine(way1);
        Console.WriteLine(way2);
    }
}
