namespace StoreFlow.Models
{
    // Represents employee in store, with their properties
    public class Employee
    {
        // Primary key - Id of the employee
        public int Id { get; set; }

        // Employee first name - Required, max length 100
        public string FirstName { get; set; } = string.Empty;

        // Employee last name - Required, max length 100
        public string LastName { get; set; } = string.Empty;

        // Employee role - Cashier or Manager
        public string Role { get; set; } = "Cashier";

        // Is employee is currently active
        public bool IsActive { get; set; } = true;
    }
}
