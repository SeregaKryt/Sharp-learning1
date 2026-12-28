using System;

namespace Lesson2;

class ProgramLesson2
{
    static void Main(string[] args)
    {
        // Задача 1
        {
            Console.Write("Введите N: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 1; i <= n; i++)
            {
                if (i > 1)
                    Console.Write(" ");
                Console.Write(i);
            }
            Console.WriteLine();
        }

        // Задача 2
        {
            Console.Write("Введите N: ");
            int n = int.Parse(Console.ReadLine());
            int result = 0;
            for (int i = 1; i <= n; i++)
            {
                result += i;
            }
            Console.WriteLine(result);
        }

        // Задача 3
        {
            Console.Write("Введите N: ");
            int n = int.Parse(Console.ReadLine());
            int count = 0;
            for (int i = 1; i <= n; i++)
            {
                if (i % 2 == 0)
                    count += 1;
            }
            Console.WriteLine(count);
        }

        // Задача 4
        {
            Console.Write("Введите K: ");
            int k = int.Parse(Console.ReadLine());
            int i = 1;
            while (i <= 10)
            {
                int result = k * i;
                Console.WriteLine($"{k} x {i} = {result}");
                i++;
            }
        }

        // Задача 5
        {
            Console.Write("Введите N: ");
            int n = int.Parse(Console.ReadLine());
            long result = 1;
            Console.Write("N!=");
            for (long i = 1; i <= n; i++)
            {
                result = result * i;
            }
            Console.WriteLine(result);
        }

        // Задача 6
        {
            Console.Write("Введите N: ");
            int n = int.Parse(Console.ReadLine());
            int result = 0;

            if (n == 0)
            {
                result = 1;
            }
            else
            {
                while (n > 0)
                {
                    n = n / 10;
                    result += 1;
                }
            }
            Console.WriteLine(result);
        }

        // Задача 7
        {
            Console.Write("Введите N: ");
            int n = int.Parse(Console.ReadLine());
            int result = 0;

            while (n > 0)
            {
                result = result + (n % 10);
                n = n / 10;
            }
            Console.WriteLine(result);
        }

        // Задача 8
        {
            Console.Write("Введите N: ");
            int n = int.Parse(Console.ReadLine());
            int result = 0;

            while (n > 0)
            {
                result = result * 10 + (n % 10);
                n = n / 10;
            }
            Console.WriteLine(result);
        }

        // Задача 9
        {
            Console.Write("Введите A: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите B: ");
            int b = int.Parse(Console.ReadLine());

            long result = 1;
            for (int i = 0; i < b; i++)
            {
                result = result * a;
            }
            Console.WriteLine(result);
        }

        // Задача 10
        {
            Console.Write("Введите N: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = n; i >= 1; i--)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine("Старт!");
        }
    }
}

