using System;
using System.Collections.Generic;
using System.Linq;

class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

class Student
{
    public string Name { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== TASK 4: LINQ BASICS ===");

        // 1) Projection (Square numbers)
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        var squaredNumbers = numbers.Select(n => n * n).ToList();

        Console.WriteLine("Squared Numbers:");
        squaredNumbers.ForEach(n => Console.Write(n + " "));
        Console.WriteLine("\n");

        // 2) Filtering (Books priced above 1000)
        List<Book> books = new List<Book>
        {
            new Book { Title = "Book A", Price = 800 },
            new Book { Title = "Book B", Price = 1500 },
            new Book { Title = "Book C", Price = 1200 }
        };

        var premiumBooks = books.Where(b => b.Price > 1000);

        Console.WriteLine("Premium Books (Price > 1000):");
        foreach (var b in premiumBooks)
            Console.WriteLine($"{b.Title} - Rs. {b.Price}");
        Console.WriteLine();

        // 3) Sorting (AAA scholarship list)
        List<Student> students = new List<Student>
        {
            new Student { Name = "Sital" },
            new Student { Name = "Sandhya" },
            new Student { Name = "Kritika" },
            new Student { Name = "Bhumika" },
            new Student { Name = "Nispal" },
            new Student { Name = "Safal" },
            new Student { Name = "Ranjan" },
            new Student { Name = "Aryant" },
            new Student { Name = "Manish" },
            new Student { Name = "Apekshya" }
        };

        var sortedStudents = students.OrderBy(s => s.Name);

        Console.WriteLine("Sorted Students:");
        foreach (var s in sortedStudents)
            Console.WriteLine(s.Name);

        Console.ReadLine();
    }
}