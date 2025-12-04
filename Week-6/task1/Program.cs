using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TASK 1: Expression Bodied Members ===");

            Rectangle rect = new Rectangle(20, 10);

            Console.WriteLine($"Length: {rect.Length}");
            Console.WriteLine($"Width: {rect.Width}");
            Console.WriteLine($"Area: {rect.Area}");
            Console.WriteLine($"Perimeter: {rect.Perimeter()}");

            Console.ReadLine();
        }
    }
}