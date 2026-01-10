namespace OperatorOverloadAssignment
{
    /// <summary>
    /// Employee class with overloaded comparison operators
    /// </summary>
    public class Employee
    {
        // Property to store the employee's unique identifier
        public int Id { get; set; }
        
        // Property to store the employee's first name
        public string? FirstName { get; set; }
        
        // Property to store the employee's last name
        public string? LastName { get; set; }

        /// <summary>
        /// Overload the == operator to compare two Employee objects by their Id property
        /// </summary>
        /// <param name="employee1">First Employee object to compare</param>
        /// <param name="employee2">Second Employee object to compare</param>
        /// <returns>True if both employees have the same Id, false otherwise</returns>
        public static bool operator ==(Employee employee1, Employee employee2)
        {
            // Check if both references are null or the same instance
            if (ReferenceEquals(employee1, employee2))
            {
                return true;
            }

            // Check if either employee is null (if we get here, they can't both be null)
            if (employee1 is null || employee2 is null)
            {
                return false;
            }

            // Compare the Id properties of both employees
            return employee1.Id == employee2.Id;
        }

        /// <summary>
        /// Overload the != operator to compare two Employee objects by their Id property
        /// Comparison operators must be overloaded in pairs, so != is required when == is overloaded
        /// </summary>
        /// <param name="employee1">First Employee object to compare</param>
        /// <param name="employee2">Second Employee object to compare</param>
        /// <returns>True if employees have different Ids, false if they have the same Id</returns>
        public static bool operator !=(Employee employee1, Employee employee2)
        {
            // Return the opposite of the == operator result
            return !(employee1 == employee2);
        }

        /// <summary>
        /// Override the Equals method to maintain consistency with the overloaded == operator
        /// </summary>
        /// <param name="obj">Object to compare with this Employee</param>
        /// <returns>True if objects are equal based on Id, false otherwise</returns>
        public override bool Equals(object? obj)
        {
            // Check if the object is null or not an Employee
            if (obj is not Employee employee)
            {
                return false;
            }

            // Use the overloaded == operator for comparison
            return this == employee;
        }

        /// <summary>
        /// Override GetHashCode to maintain consistency with Equals method
        /// </summary>
        /// <returns>Hash code based on the Id property</returns>
        public override int GetHashCode()
        {
            // Return the hash code of the Id property
            return Id.GetHashCode();
        }
    }
}