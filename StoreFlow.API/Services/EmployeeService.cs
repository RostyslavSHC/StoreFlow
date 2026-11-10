using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        // Constructor - Get AppDbContext using Dependency Injection
        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        // Get all employees from database
        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        // Get employee by Id
        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id);
        }
    }
}
