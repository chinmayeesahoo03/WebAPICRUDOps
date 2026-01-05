using Microsoft.EntityFrameworkCore;
using WebAPICRUDOps.Data;
using WebAPICRUDOps.Models;
using WebAPICRUDOps.Repositories;
using WebAPICRUDOps.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("ProductsDb"));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
using (var scope = app.Services.CreateScope()) { var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); if (!db.Products.Any()) { db.Products.AddRange(new Product { Name = "Laptop", Price = 1200m }, new Product { Name = "Headphones", Price = 150m }); await db.SaveChangesAsync(); } }
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
public partial class Program { }