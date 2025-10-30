using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Напишите свою оценку:");
            int a = Convert.ToInt32(Console.ReadLine());
            if (a == 5) 
            {
                Console.WriteLine("Отлично!");
            }
            else if (a == 4)
            {
                Console.WriteLine("Хорошо");
            }
            else if (a == 3)
            {
                Console.WriteLine("Удолетворительно");
            }
            if (a == 2)
            {
                Console.WriteLine("Лох");
            }
            
            Console.ReadKey();
        }
    }
}
