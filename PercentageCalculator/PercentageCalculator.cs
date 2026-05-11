namespace PercentageCalculator
{
    /// <summary>
    /// Calculator class for performing various percentage-related calculations
    /// </summary>
    public class Calculator
    {
        /// <summary>
        /// Calculates what percentage a value is of a total
        /// Formula: (Value / Total) * 100
        /// </summary>
        /// <param name="value">The value to calculate percentage for</param>
        /// <param name="total">The total value</param>
        /// <returns>The percentage</returns>
        public double CalculatePercentage(double value, double total)
        {
            if (total == 0)
                throw new ArgumentException("Total value cannot be zero");

            return (value / total) * 100;
        }

        /// <summary>
        /// Calculates what is a certain percentage of a value
        /// Formula: (Percentage / 100) * Value
        /// </summary>
        /// <param name="percentage">The percentage to calculate</param>
        /// <param name="value">The value to calculate percentage of</param>
        /// <returns>The calculated amount</returns>
        public double PercentageOf(double percentage, double value)
        {
            return (percentage / 100) * value;
        }

        /// <summary>
        /// Calculates the percentage increase between two values
        /// Formula: ((New - Original) / Original) * 100
        /// </summary>
        /// <param name="originalValue">The original value</param>
        /// <param name="newValue">The new value</param>
        /// <returns>The percentage increase</returns>
        public double PercentageIncrease(double originalValue, double newValue)
        {
            if (originalValue == 0)
                throw new ArgumentException("Original value cannot be zero");

            return ((newValue - originalValue) / originalValue) * 100;
        }

        /// <summary>
        /// Calculates the percentage decrease between two values
        /// Formula: ((Original - New) / Original) * 100
        /// </summary>
        /// <param name="originalValue">The original value</param>
        /// <param name="newValue">The new value</param>
        /// <returns>The percentage decrease</returns>
        public double PercentageDecrease(double originalValue, double newValue)
        {
            if (originalValue == 0)
                throw new ArgumentException("Original value cannot be zero");

            return ((originalValue - newValue) / originalValue) * 100;
        }

        /// <summary>
        /// Calculates discount amount and final price
        /// </summary>
        /// <param name="originalPrice">The original price</param>
        /// <param name="discountPercentage">The discount percentage</param>
        /// <returns>A tuple containing discount amount and final price</returns>
        public (double DiscountAmount, double FinalPrice) CalculateDiscount(double originalPrice, double discountPercentage)
        {
            double discountAmount = PercentageOf(discountPercentage, originalPrice);
            double finalPrice = originalPrice - discountAmount;
            return (discountAmount, finalPrice);
        }
    }
}
