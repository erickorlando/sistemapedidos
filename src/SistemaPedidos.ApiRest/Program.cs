using SistemaPedidos.ApiRest.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var corsConfiguration = "SistemaPedidos";

builder.Services.AddCors(config => 
    config.AddPolicy(corsConfiguration, options => 
        options
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(corsConfiguration);

app.UseHttpsRedirection();

app.MapGet("api/customers", () =>  new List<Customer>
{
    new Customer { Id = 1, Name = "John Doe", Email = "john.doe@example.com" },
    new Customer { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com" }
});

app.Run();
