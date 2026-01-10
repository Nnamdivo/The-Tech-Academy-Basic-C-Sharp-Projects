namespace InterfaceAssignment
{
    /// <summary>
    /// Main program entry point for the console application
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method that demonstrates polymorphism using the IQuittable interface
        /// </summary>
        /// <param name="args">Command line arguments (not used in this program)</param>
        static void Main(string[] args)
        {
            // Create a new Employee object and set its properties
            Employee employee = new Employee();
            // Set the employee's first name
            employee.FirstName = "John";
            // Set the employee's last name
            employee.LastName = "Doe";

            // Use polymorphism to create an object of type IQuittable
            // This works because Employee implements the IQuittable interface
            IQuittable quittable = employee;

            // Call the Quit() method on the IQuittable interface object
            // This demonstrates polymorphism - the interface reference calls the Employee's implementation
            quittable.Quit();

            // Keep the console window open until the user presses a key
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}