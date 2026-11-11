using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; // Needed to use [JsonIgnore] when converting objects to JSON


namespace StoreFlow.API.Models
{
    // Represents product category in store, including its name and it's products
    public class Category
    {
        // Primary key
        public int Id { get; set; }

        // Category name - Required, max length 100
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Navigation property 
        // 1 category can have many products
        [JsonIgnore] // Prevents JSON loop between Category and Product. Because Category has Product, and Product has Category
        // Before I didn't have API and MVC used C# objects directly, but now when API converts models to JSON, it examines object's porperties
        public ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
