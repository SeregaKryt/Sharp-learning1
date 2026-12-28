using System;

namespace Lesson2;

class ProgaramLeson2
{
   static void Main(string[] args)
    {
        Console.Write("Введите N:");
        int n = int.Parse(Console.ReadLine());
        for (int i=1;i<=n;i++ )
        {
           
            if (i > 1)
            {
                Console.Write(" ");

            }
            Console.Write(i);
          
        }

    }
}

