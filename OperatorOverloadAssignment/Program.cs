namespace OperatorOverloadAssignment
{
    /// <summary>
    /// Main program entry point for the console application
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method that demonstrates the overloaded == and != operators
        /// </summary>
        /// <param name="args">Command line arguments (not used in this program)</param>
        static void Main(string[] args)
        {
            // Instantiate the first Employee object
            Employee employee1 = new Employee();
            // Assign an Id value to the first employee
            employee1.Id = 1;
            // Assign a first name to the first employee
            employee1.FirstName = "John";
            // Assign a last name to the first employee
            employee1.LastName = "Doe";

            // Instantiate the second Employee object
            Employee employee2 = new Employee();
            // Assign an Id value to the second employee (same as first employee)
            employee2.Id = 1;
            // Assign a first name to the second employee (different from first employee)
            employee2.FirstName = "Jane";
            // Assign a last name to the second employee (different from first employee)
            employee2.LastName = "Smith";

            // Compare the two Employee objects using the overloaded == operator
            // This will return true because both employees have the same Id (1)
            bool areEqual = employee1 == employee2;

            // Display the result of the == comparison to the screen
            Console.WriteLine($"employee1 == employee2: {areEqual} (Both have Id = 1)");

            // Compare the two Employee objects using the overloaded != operator
            // This will return false because both employees have the same Id
            bool areNotEqual = employee1 != employee2;

            // Display the result of the != comparison to the screen
            Console.WriteLine($"employee1 != employee2: {areNotEqual}");

            // Create a third Employee object with a different Id
            Employee employee3 = new Employee();
            // Assign a different Id value to the third employee
            employee3.Id = 2;
            // Assign a first name to the third employee
            employee3.FirstName = "Bob";
            // Assign a last name to the third employee
            employee3.LastName = "Johnson";

            // Compare employee1 and employee3 using the overloaded == operator
            // This will return false because they have different Ids (1 vs 2)
            bool areEqual2 = employee1 == employee3;

            // Display the result of the comparison
            Console.WriteLine($"\nemployee1 == employee3: {areEqual2} (Different Ids: 1 vs 2)");

            // Compare employee1 and employee3 using the overloaded != operator
            // This will return true because they have different Ids
            bool areNotEqual2 = employee1 != employee3;

            // Display the result of the != comparison
            Console.WriteLine($"employee1 != employee3: {areNotEqual2}");

            // Keep the console window open until the user presses a key
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}