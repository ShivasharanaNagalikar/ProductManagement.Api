using Microsoft.EntityFrameworkCore;
using ProductManagement.Api.Data;
using ProductManagement.Api.Services.Interfaces;
using ProductManagement.Api.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

// Database registration
builder.Services.AddDbContext<ProductManagementDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Health check
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ProductManagementDbContext>();

// Application services
builder.Services.AddScoped<IProductService, ProductService>();
var app = builder.Build();

// Configure HTTP pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();