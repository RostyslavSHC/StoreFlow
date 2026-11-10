using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);




builder.Services.AddScoped<IProductService, ProductService>(); // Register ProductService using Dependency Injection
builder.Services.AddScoped<ICategoryService, CategoryService>(); // Register CategoryService using Dependency Injection
builder.Services.AddScoped<ISaleService, SaleService>(); // Register SaleService using Dependency Injection
builder.Services.AddScoped<IEmployeeService, EmployeeService>(); // Register EmployeeService using Dependency Injection
builder.Services.AddScoped<IPromotionService, PromotionService>();




// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
