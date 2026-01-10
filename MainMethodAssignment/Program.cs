namespace MainMethodAssignment
{
    /// <summary>
    /// Main program entry point for the console application
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method that demonstrates the overloaded PerformMath methods
        /// </summary>
        /// <param name="args">Command line arguments (not used in this program)</param>
        static void Main(string[] args)
        {
            // Instantiate the MathOperations class to access its methods
            MathOperations mathOps = new MathOperations();

            // Call the first overloaded method with an integer parameter
            int integerInput = 15;
            // Perform math operation on the integer
            int integerResult = mathOps.PerformMath(integerInput);
            // Display the result to the screen
            Console.WriteLine($"Result of PerformMath with integer {integerInput}: {integerResult}");

            // Call the second overloaded method with a decimal parameter
            decimal decimalInput = 7.5m;
            // Perform math operation on the decimal
            int decimalResult = mathOps.PerformMath(decimalInput);
            // Display the result to the screen
            Console.WriteLine($"Result of PerformMath with decimal {decimalInput}: {decimalResult}");

            // Call the third overloaded method with a string parameter that equates to an integer
            string stringInput = "25";
            // Perform math operation on the string (after conversion to integer)
            int stringResult = mathOps.PerformMath(stringInput);
            // Display the result to the screen
            Console.WriteLine($"Result of PerformMath with string \"{stringInput}\": {stringResult}");

            // Keep the console window open until the user presses a key
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}