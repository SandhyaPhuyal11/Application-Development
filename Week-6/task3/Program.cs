using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_3
{
    internal class Program
    {
        // Method that uses Func<int, bool>
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (var n in numbers)
            {
                if (condition(n))
                    Console.WriteLine(n);
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== TASK 3: Built-in Func Delegate ===");

            int[] numbers = { 15, 22, 18, 13, 9, 12, 35, 4 };

            Console.WriteLine("Even Numbers:");
            ProcessNumbers(numbers, n => n % 2 == 0);

            Console.WriteLine("\nNumbers Greater Than 10:");
            ProcessNumbers(numbers, n => n > 10);

            Console.ReadLine();
        }
    }
}