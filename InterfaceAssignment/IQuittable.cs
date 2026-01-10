namespace InterfaceAssignment
{
    /// <summary>
    /// Interface that defines a contract for classes that can quit
    /// </summary>
    public interface IQuittable
    {
        /// <summary>
        /// Method that must be implemented by any class that implements this interface
        /// </summary>
        void Quit();
    }
}