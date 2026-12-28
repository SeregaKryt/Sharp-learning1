using System;

namespace Lesson2;

class ProgaramLeson2
{
   static void Main(string[] args)
    {
      //Задача 1 
        Console.Write("Введите N:");
        int n = int.Parse(Console.ReadLine());
        for (int i=1;i<=n;i++ )
        {
           
            if (i > 1)
            {
                Console.Write(" ");

            }
            Console.Write(i);
          //Задача 2
                   int result = 0;
        Console.Write("Введите N:");
        int n = int.Parse(Console.ReadLine());
        for (int i =0; i<=n; i++)
        {
            
            result+=i;

           
        }
        Console.Write(result);
        }
         //Задача 3
              int count = 0;
        Console.Write("Введите N:");
        int n = int.Parse(Console.ReadLine());
        for (int i =1; i<=n; i++)
        {
            
            if (i % 2 == 0)
            {
                count +=1;

            }
           
        }
        Console.Write(count);
        //Задача 4
                 int count = 0;
        Console.Write("Введите K:");
        int k = int.Parse(Console.ReadLine());
        int i = 1;
        int result = 0;
        while (i <= 10)
        {


            result = k * i;
            Console.WriteLine($"{k} x {i} = {result}");
            i++;
        }   
        //Задача 5
              int count = 0;
        Console.Write("Введите N:");
        int n = int.Parse(Console.ReadLine());
        long result = 1;
        Console.Write("N!=");
        for (long i = 1; i <= n; i++)
        {
            
            result = result * i;
        }
        Console.Write(result);
        //Задача 6
                 int result = 0;
        Console.Write("Введите N:");
        int n = int.Parse(Console.ReadLine());
        if (n==0)
        {
            Console.WriteLine(1);
            return;
        }
        while (n > 0)
        {
            n = n / 10;
            result+=1;
        }
        Console.WriteLine(result);
        //Задача 7
              int result = 0;
        Console.Write("Введите N:");
        int n = int.Parse(Console.ReadLine());
        if (n==0)
        {
            Console.WriteLine(0);
            return;
        }
        while (n > 0)
        {
            
            
            result= result + (n % 10); 
            n = n / 10;

            
        }
        Console.WriteLine(result);
       //Задача 8
              int result = 0;
        Console.Write("Введите N:");
        int n = int.Parse(Console.ReadLine());
  
        while (n > 0)
        {
            result = result * 10 + (n % 10);
            n=n / 10;
        }
        Console.WriteLine(result);
       //Задача 9
              long result = 1;
        Console.Write("Введите А:");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите Б:");
        int b = int.Parse(Console.ReadLine());
        for(int i = 0; i<b; i++)
        {
            result = result * a;
        }

        Console.WriteLine(result);
      //Задача 10 
              Console.Write("Введите N:");
        int n = int.Parse(Console.ReadLine());
        for (int i = n; i >= 1; i--)
        {

            
            
                Console.Write(i+" ");

            
            

        }
        Console.Write("Старт!");
    }
}

