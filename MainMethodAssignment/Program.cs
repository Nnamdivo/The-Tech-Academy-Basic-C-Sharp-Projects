namespace MainMethodAssignment
{
    /// <summary>
    /// Main program entry point for the console application
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method that demonstrates calling PerformMath with normal and named parameters
        /// </summary>
        /// <param name="args">Command line arguments (not used in this program)</param>
        static void Main(string[] args)
        {
            // Instantiate the MathOperations class to access its methods
            MathOperations mathOps = new MathOperations();

            // Call the method normally with two integer parameters
            Console.WriteLine("Calling PerformMath normally:");
            mathOps.PerformMath(10, 20);

            // Call the method using named parameters
            Console.WriteLine("\nCalling PerformMath with named parameters:");
            mathOps.PerformMath(firstNumber: 15, secondNumber: 30);

            // Keep the console window open until the user presses a key
            Console.WriteLine("\nPress any key to exit...");
            try
            {
                Console.ReadKey();
            }
            catch (InvalidOperationException)
            {
                // Console input not available, program will exit normally
            }
        }
    }
}