namespace MainMethodAssignment
{
    /// <summary>
    /// Class containing overloaded methods for performing different math operations
    /// </summary>
    public class MathOperations
    {
        /// <summary>
        /// First overloaded method that takes an integer, performs addition, and returns an integer
        /// </summary>
        /// <param name="number">The integer input value</param>
        /// <returns>The result of the math operation as an integer</returns>
        public int PerformMath(int number)
        {
            // Add 10 to the input integer and return the result
            return number + 10;
        }

        /// <summary>
        /// Second overloaded method that takes a decimal, performs multiplication, and returns an integer
        /// </summary>
        /// <param name="number">The decimal input value</param>
        /// <returns>The result of the math operation as an integer</returns>
        public int PerformMath(decimal number)
        {
            // Multiply the decimal by 5, then convert to integer and return
            return (int)(number * 5);
        }

        /// <summary>
        /// Third overloaded method that takes a string, converts it to integer if possible, performs subtraction, and returns an integer
        /// </summary>
        /// <param name="numberString">The string input that should represent an integer</param>
        /// <returns>The result of the math operation as an integer, or 0 if conversion fails</returns>
        public int PerformMath(string numberString)
        {
            // Try to convert the string to an integer
            if (int.TryParse(numberString, out int number))
            {
                // If conversion successful, subtract 3 from the integer and return
                return number - 3;
            }
            else
            {
                // If conversion fails, return 0 as a default value
                return 0;
            }
        }
    }
}