using System;
using System.Collections.Generic;
using System.Linq;

class CashierSales
{
    public string Cashier { get; set; }
    public double Sales { get; set; }
}

class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Music
{
    public string Title { get; set; }
    public int DurationSec { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== TASK 5: LINQ CONTINUED ===");

        // Aggregation
        List<CashierSales> salesList = new List<CashierSales>
        {
            new CashierSales{Cashier="Ranjan", Sales=2200},
            new CashierSales{Cashier="Aryant", Sales=4500},
            new CashierSales{Cashier="Manish", Sales=3200}
        };

        Console.WriteLine($"Total Cashiers: {salesList.Count()}");
        Console.WriteLine($"Total Sales: {salesList.Sum(s => s.Sales)}");
        Console.WriteLine($"Highest Sale: {salesList.Max(s => s.Sales)}");
        Console.WriteLine($"Lowest Sale: {salesList.Min(s => s.Sales)}");
        Console.WriteLine($"Average Sale: {salesList.Average(s => s.Sales)}\n");

        // Quantifiers
        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant{Name="Sandhya", Age=17},
            new Applicant{Name="Sital", Age=20},
            new Applicant{Name="Sandhya", Age=16}
        };

        Console.WriteLine("Any applicant under 18? " + applicants.Any(a => a.Age < 18));
        Console.WriteLine("Are all applicants above 16? " + applicants.All(a => a.Age > 16) + "\n");

        // Element Operators
        List<Music> songs = new List<Music>
        {
            new Music{Title="Song1", DurationSec=400},
            new Music{Title="Song2", DurationSec=500},
            new Music{Title="Song3", DurationSec=600}
        };

        Console.WriteLine("First Song: " + songs.First().Title);
        Console.WriteLine("Last Song: " + songs.Last().Title);

        Console.WriteLine("First song > 4 minutes: " +
            songs.First(s => s.DurationSec > 240).Title);

        var safeSong = songs.FirstOrDefault(s => s.DurationSec > 600);
        Console.WriteLine("Song > 10 minutes (safe): " + (safeSong?.Title ?? "No song found"));

        Console.ReadLine();
    }
}