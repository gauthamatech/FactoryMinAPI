using Microsoft.EntityFrameworkCore;
using FactoryMinApi.Data;
using FactoryMinApi.Endpoints;
using FactoryMinApi.Interfaces;
using FactoryMinApi.Factories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Factory Pattern services
builder.Services.AddScoped<CategoryFactory>();
builder.Services.AddScoped<ProductFactory>();
builder.Services.AddScoped<OrderFactory>();
builder.Services.AddScoped<IEntityFactoryProvider, EntityFactoryProvider>();

// Add API documentation services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Factory Pattern Minimal API Demo", 
        Version = "v1",
        Description = "A Minimal API demonstrating the Factory Abstract Pattern with Entity Framework Core"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Map API endpoints using Factory Pattern
app.MapCategoryEndpoints();
app.MapProductEndpoints();
app.MapOrderEndpoints();


app.Run();
