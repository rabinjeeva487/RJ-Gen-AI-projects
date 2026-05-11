using PercentageCalculator;

class Program
{
    static void Main(string[] args)
    {
        var calculator = new Calculator();
        bool exitApp = false;

        Console.WriteLine("\n=====================================");
        Console.WriteLine("   Welcome to Percentage Calculator");
        Console.WriteLine("=====================================");

        while (!exitApp)
        {
            DisplayMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CalculatePercentage(calculator);
                    break;
                case "2":
                    CalculatePercentageOf(calculator);
                    break;
                case "3":
                    CalculatePercentageIncrease(calculator);
                    break;
                case "4":
                    CalculatePercentageDecrease(calculator);
                    break;
                case "5":
                    CalculateDiscount(calculator);
                    break;
                case "6":
                    exitApp = true;
                    Console.WriteLine("\nThank you for using Percentage Calculator!");
                    break;
                default:
                    Console.WriteLine("\n❌ Invalid choice. Please try again.\n");
                    break;
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n--- Select an Operation ---");
        Console.WriteLine("1. Calculate Percentage (What % is X of Y?)");
        Console.WriteLine("2. Calculate Percentage Of (What is X% of Y?)");
        Console.WriteLine("3. Calculate Percentage Increase");
        Console.WriteLine("4. Calculate Percentage Decrease");
        Console.WriteLine("5. Calculate Discount");
        Console.WriteLine("6. Exit");
        Console.Write("\nEnter your choice (1-6): ");
    }

    static void CalculatePercentage(Calculator calculator)
    {
        Console.Write("\nEnter value: ");
        if (!double.TryParse(Console.ReadLine(), out double value))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        Console.Write("Enter total value: ");
        if (!double.TryParse(Console.ReadLine(), out double total))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        double result = calculator.CalculatePercentage(value, total);
        Console.WriteLine($"\n✅ {value} is {result:F2}% of {total}");
    }

    static void CalculatePercentageOf(Calculator calculator)
    {
        Console.Write("\nEnter percentage: ");
        if (!double.TryParse(Console.ReadLine(), out double percentage))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        Console.Write("Enter value: ");
        if (!double.TryParse(Console.ReadLine(), out double value))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        double result = calculator.PercentageOf(percentage, value);
        Console.WriteLine($"\n✅ {percentage}% of {value} is {result:F2}");
    }

    static void CalculatePercentageIncrease(Calculator calculator)
    {
        Console.Write("\nEnter original value: ");
        if (!double.TryParse(Console.ReadLine(), out double original))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        Console.Write("Enter new value: ");
        if (!double.TryParse(Console.ReadLine(), out double newValue))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        double result = calculator.PercentageIncrease(original, newValue);
        Console.WriteLine($"\n✅ Percentage increase from {original} to {newValue} is {result:F2}%");
    }

    static void CalculatePercentageDecrease(Calculator calculator)
    {
        Console.Write("\nEnter original value: ");
        if (!double.TryParse(Console.ReadLine(), out double original))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        Console.Write("Enter new value: ");
        if (!double.TryParse(Console.ReadLine(), out double newValue))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        double result = calculator.PercentageDecrease(original, newValue);
        Console.WriteLine($"\n✅ Percentage decrease from {original} to {newValue} is {result:F2}%");
    }

    static void CalculateDiscount(Calculator calculator)
    {
        Console.Write("\nEnter original price: ");
        if (!double.TryParse(Console.ReadLine(), out double price))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        Console.Write("Enter discount percentage: ");
        if (!double.TryParse(Console.ReadLine(), out double discountPercent))
        {
            Console.WriteLine("❌ Invalid input!");
            return;
        }

        var (discountAmount, finalPrice) = calculator.CalculateDiscount(price, discountPercent);
        Console.WriteLine($"\n✅ Original Price: ${price:F2}");
        Console.WriteLine($"   Discount Amount: ${discountAmount:F2}");
        Console.WriteLine($"   Final Price: ${finalPrice:F2}");
    }
}
