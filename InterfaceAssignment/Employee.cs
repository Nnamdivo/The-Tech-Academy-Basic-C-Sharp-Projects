namespace InterfaceAssignment
{
    /// <summary>
    /// Employee class that implements the IQuittable interface
    /// </summary>
    public class Employee : IQuittable
    {
        // Property to store the employee's first name
        public string? FirstName { get; set; }
        
        // Property to store the employee's last name
        public string? LastName { get; set; }

        /// <summary>
        /// Implementation of the Quit() method from the IQuittable interface
        /// This method displays a message indicating the employee has quit
        /// </summary>
        public void Quit()
        {
            // Display a message showing the employee has quit their job
            Console.WriteLine($"{FirstName} {LastName} has quit the company.");
        }
    }
}