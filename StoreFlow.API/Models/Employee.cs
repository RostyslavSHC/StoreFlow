using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StoreFlow.API.Models
{
    public class Employee
    {
        // Primary key - Id of the employee
        public int Id { get; set; }

        // Employee first name - Required, max length 100
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        // Employee last name - Required, max length 100
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        // Employee role - Cashier or Manager
        [Required]
        [StringLength(30)]
        public string Role { get; set; } = "Cashier";

        // Is employee is currently active
        public bool IsActive { get; set; } = true;

        // Navigation property
        // 1 employee can complete many sales
        [JsonIgnore] // JsonIgnore prevents a JSON loop between Employee and Sale when returning API data
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
