using StoreFlow.API.Models;


namespace StoreFlow.API.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllAsync(); // Get all employees from database
        Task<Employee?> GetByIdAsync(int id); // Get employee by Id
    }
}
