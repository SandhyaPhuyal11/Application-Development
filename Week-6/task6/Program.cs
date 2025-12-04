using System;
using System.Collections.Generic;
using System.Linq;

class TourBooking
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDays { get; set; }
    public bool IsInternational { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== TASK 6: LINQ ADVANCED ===");

        List<TourBooking> tours = new List<TourBooking>
        {
            new TourBooking{CustomerName="Sandhya", Destination="Australia", Price=50000, DurationInDays=6, IsInternational=true},
            new TourBooking{CustomerName="Bhumika", Destination="Japan", Price=80000, DurationInDays=3, IsInternational=false},
            new TourBooking{CustomerName="Sital", Destination="Dubai", Price=65000, DurationInDays=2, IsInternational=true},
            new TourBooking{CustomerName="Arya", Destination="Thailand", Price=80000, DurationInDays=5, IsInternational=false}
        };

        // Step 1: Filter
        var filtered = tours.Where(t => t.Price > 10000 && t.DurationInDays > 4);

        // Step 2: Transform (Projection)
        var projected = filtered.Select(t => new
        {
            t.CustomerName,
            t.Destination,
            Category = t.IsInternational ? "International" : "Domestic",
            t.Price
        });

        // Step 3: Sorting (Domestic first, then by price)
        var sorted = projected.OrderBy(t => t.Category)
                              .ThenBy(t => t.Price);

        // Step 4: Display
        Console.WriteLine("Filtered, Sorted & Transformed Tours:\n");

        foreach (var t in sorted)
        {
            Console.WriteLine(
                $"Customer: {t.CustomerName}, Destination: {t.Destination}, Category: {t.Category}, Price: {t.Price}"
            );
        }

        Console.ReadLine();
    }
}