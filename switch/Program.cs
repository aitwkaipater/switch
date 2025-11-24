using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @switch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nМеню:");
                Console.WriteLine("1 – Сложить");
                Console.WriteLine("2 – Вычесть");
                Console.WriteLine("3 – Выход");
                Console.Write("Ваш выбор: ");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 3)
                    break;

                Console.Write("Введите первое число: ");
                int a = int.Parse(Console.ReadLine());
                Console.Write("Введите второе число: ");
                int b = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: Console.WriteLine($"Результат: {a + b}"); break;
                    case 2: Console.WriteLine($"Результат: {a - b}"); break;
                    default: Console.WriteLine("Неизвестная команда"); break;
                }
            }

        }
    }
}
