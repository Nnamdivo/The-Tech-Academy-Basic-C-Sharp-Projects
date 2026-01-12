namespace MainMethodAssignment
{
    /// <summary>
    /// Class containing a method for performing math operations
    /// </summary>
    public class MathOperations
    {
        /// <summary>
        /// Method that takes two integers, performs a math operation on the first, and displays the second
        /// </summary>
        /// <param name="firstNumber">The first integer to perform math operation on</param>
        /// <param name="secondNumber">The second integer to display to the console</param>
        public void PerformMath(int firstNumber, int secondNumber)
        {
            // Perform a math operation on the first integer (multiply by 2)
            int result = firstNumber * 2;
            // Display the result of the math operation
            Console.WriteLine($"Result of math operation on {firstNumber}: {result}");
            // Display the second integer to the console
            Console.WriteLine($"Second integer: {secondNumber}");
        }
    }
}