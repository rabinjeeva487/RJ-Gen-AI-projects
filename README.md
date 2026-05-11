# Percentage Calculator - .NET Core Application

A simple and interactive console application for performing various percentage calculations built with .NET Core and C#.

## 🎯 Features

- **Calculate Percentage**: Find what percentage X is of Y
- **Percentage Of**: Calculate X% of Y
- **Percentage Increase**: Calculate the percentage increase between two values
- **Percentage Decrease**: Calculate the percentage decrease between two values
- **Discount Calculator**: Calculate discounts and final prices
- **Input Validation**: Error handling for invalid inputs
- **User-Friendly Interface**: Menu-driven console UI

## 📋 Prerequisites

- .NET 8.0 SDK or later
- A terminal or command prompt

## 🚀 Installation & Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/rabinjeeva487/RJ-Gen-AI-projects.git
   cd RJ-Gen-AI-projects/PercentageCalculator
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Build the project:
   ```bash
   dotnet build
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

## 💡 Usage Examples

### Example 1: Calculate Percentage
```
Enter value: 25
Enter total value: 100
✅ 25 is 25.00% of 100
```

### Example 2: Percentage Of
```
Enter percentage: 20
Enter value: 150
✅ 20% of 150 is 30.00
```

### Example 3: Percentage Increase
```
Enter original value: 100
Enter new value: 150
✅ Percentage increase from 100 to 150 is 50.00%
```

### Example 4: Discount Calculator
```
Enter original price: 100
Enter discount percentage: 20
✅ Original Price: $100.00
   Discount Amount: $20.00
   Final Price: $80.00
```

## 📁 Project Structure

```
PercentageCalculator/
├── Program.cs                      # Main entry point and UI
├── PercentageCalculator.cs        # Core calculator logic
├── PercentageCalculator.csproj    # Project configuration
└── README.md                       # This file
```

## 🔧 Technical Details

### PercentageCalculator.cs
Contains the `Calculator` class with the following methods:

- `CalculatePercentage(value, total)`: (value / total) × 100
- `PercentageOf(percentage, value)`: (percentage / 100) × value
- `PercentageIncrease(original, new)`: ((new - original) / original) × 100
- `PercentageDecrease(original, new)`: ((original - new) / original) × 100
- `CalculateDiscount(price, discount%)`: Returns tuple (discountAmount, finalPrice)

### Program.cs
Provides:
- Interactive menu-driven interface
- Input validation with error handling
- Formatted output with emojis for better UX

## ✅ Error Handling

- Division by zero protection
- Invalid input handling
- Exception messages for edge cases

## 📝 License

Free to use and modify

## 🤝 Contributing

Feel free to fork, modify, and improve this project!

## 📧 Contact

Created for the Gen AI Projects repository by rabinjeeva487
