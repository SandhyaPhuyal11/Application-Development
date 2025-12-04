using System;

// Step 1: Create delegate
delegate int Calculate(int a, int b);

// Step 2: Create Discount delegate
delegate double DiscountStrategy(double price);

class Program
{
    // Step 3: Methods for Calculate delegate
    public static int Add(int a, int b) => a + b;
    public static int Subtract(int a, int b) => a - b;

    // Step 4: Discount methods
    public static double FestivalDiscount(double price) => price * 0.80;   // 20% discount
    public static double SeasonalDiscount(double price) => price * 0.90;   // 10% discount
    public static double NoDiscount(double price) => price;                // No discount

    static void Main(string[] args)
    {
        Console.WriteLine("=== TASK 2: Custom Delegate ===");

        // Using Calculate delegate
        Calculate calc;

        calc = Add;
        Console.WriteLine($"Add: {calc(10, 5)}");

        calc = Subtract;
        Console.WriteLine($"Subtract: {calc(10, 5)}");

        Console.WriteLine("\n=== Discount Strategy Delegate ===");

        DiscountStrategy ds;

        ds = FestivalDiscount;
        Console.WriteLine($"Festival Discount (20% off): {ds(2000)}");

        ds = SeasonalDiscount;
        Console.WriteLine($"Seasonal Discount (10% off): {ds(2000)}");

        ds = NoDiscount;
        Console.WriteLine($"No Discount: {ds(2000)}");

        Console.ReadLine();
    }
}
