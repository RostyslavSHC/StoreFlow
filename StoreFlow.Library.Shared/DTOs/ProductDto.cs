using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StoreFlow.Library.Shared.DTOs
{
    public partial class CreateProductDto
    {
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public decimal Price { get; set; }
        public decimal Rating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsActive { get; set; }
        public int CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
    }

    public partial class UpdateProductDto : CreateProductDto
    {
        public int ProductId { get; set; }
    }

    public partial class ProductDto : UpdateProductDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;
        public CategoryDto? Category { get; set; }
        public SubCategoryDto? SubCategory { get; set; }
    }
}
