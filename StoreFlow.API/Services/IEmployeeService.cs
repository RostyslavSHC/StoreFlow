using StoreFlow.API.Models;


namespace StoreFlow.API.Services
{
    // Interface that defines what operations the EmployeeService must have
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllAsync(); // Get all employees from database
        Task<Employee?> GetByIdAsync(int id); // Get employee by Id
    }
}
