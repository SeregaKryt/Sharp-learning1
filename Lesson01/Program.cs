using System;

namespace HelloWorld;

class Program
{
    static void Main(string[] args)
    {
        // Задача 1
        Console.WriteLine("Привет,введи свое имя");
        String name = Console.ReadLine();
        Console.WriteLine("Привет,введи свой год рождения");
        int year = int.Parse(Console.ReadLine());
        int age = 2026 - year;
        Console.WriteLine($"Привет,{name} Тебе примерно:{age} лет");

        // Задача 2
        float temp = float.Parse(Console.ReadLine());
        float ftemp = temp * 9f / 5f + 32f;
        Console.WriteLine(ftemp);

        // Задача 3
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

        // Задача 4
        int n1 = int.Parse(Console.ReadLine());
        int n2 = int.Parse(Console.ReadLine());
        int n3 = int.Parse(Console.ReadLine());
        int max = n1;
        if (n2 > max)
            max = n2;
        else if (n3 > max)
            max = n3;
        Console.WriteLine(max);

        // Задача 5
        int year2 = int.Parse(Console.ReadLine());

        if (year2 % 400 == 0)
            Console.WriteLine("Висакосный");
        else
            Console.WriteLine("Обычный");

        // Задача 6
        double sums = double.Parse(Console.ReadLine());
        double itog = 0;
        if (sums > 5000)
            itog = sums - sums * 0.15;
        else if (sums > 1500)
            itog = sums - sums * 0.10;
        else
            itog = sums;
        Console.WriteLine(itog);

        // Задача 7
        Console.WriteLine(7 / 2);    // прогноз: 3 | факт: 3
        Console.WriteLine(7 % 2);    // прогноз: 1 | факт: 1
        Console.WriteLine(1 / 3);    // прогноз: 0 | факт: 0
        Console.WriteLine(1 % 3);    // прогноз: 1 | факт: 1
        Console.WriteLine(10 % 10);  // прогноз: 0 | факт: 0
        Console.WriteLine(9 / 10);   // прогноз: 0 | факт: 0
        Console.WriteLine(9 % 10);   // прогноз: 9 | факт: 9

        // Задача 8
        int num = int.Parse(Console.ReadLine());

        int sot = num / 100;

        int des = (num / 10) % 10;

        int edin = num % 10;

        int sums2 = sot + des + edin;

        int perev = edin * 100 + des * 10 + sot;

        Console.WriteLine(sums2);
        Console.WriteLine(perev);

        // Задача 9
        int minutes = int.Parse(Console.ReadLine());
        int hours = minutes / 60;
        int mins = minutes % 60;
        Console.WriteLine($"{hours} ч {mins} мин");

        // Задача 10
        int n4 = int.Parse(Console.ReadLine());
        bool way1 = !(n4 < 10 || n4 > 99);
        bool way2 = n4 >= 10 && n4 <= 99;
        Console.WriteLine(way1);
        Console.WriteLine(way2);
    }
}
