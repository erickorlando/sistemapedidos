using SistemaPedidos.ApiRest.Models;
using SistemaPedidos.ApiRest.Repositories;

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

builder.Services.AddSingleton<CustomerRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(corsConfiguration);

app.MapStaticAssets();
app.UseBlazorFrameworkFiles();
app.MapFallbackToFile("index.html");

app.UseHttpsRedirection();

app.UseRouting();

app.MapGet("api/customers", (CustomerRepository repository) =>  { 
    

    return repository.List();
    
});


app.MapPost("api/customers", (Customer customer, CustomerRepository repository) =>  { 
    
    repository.Add(customer);
    
    return Results.Ok();
    
});

app.Run();
