using System;
using System.Globalization;
using System.Reflection;
using SistemaPedidos.Models;

Console.WriteLine("Bienvenidos al curso de programación con C#!");

var product = new Product();

Console.WriteLine("Ingrese el nombre del producto");
product.Name = "Panetón"; // Console.ReadLine();
// product.StartDate = new DateTime(2024, 6, 1);
// product.EndDate = new DateTime(2026, 6, 30);

var cultura = new CultureInfo("en-US");
Thread.CurrentThread.CurrentCulture = cultura; // Esto asigna la referencia cultural independiente del SO

var canadaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

// Console.WriteLine("Ingrese el valor de Fecha de Inicio:");
// product.StartDate = DateTime.Parse(Console.ReadLine() ?? string.Empty);
// Console.WriteLine("Fecha de Inicio: {0:d}", product.StartDate);

// Console.WriteLine("Ingrese el valor de Fecha de Fin:");
// product.EndDate = DateTime.Parse(Console.ReadLine() ?? string.Empty);
// Console.WriteLine("Fecha de Fin: {0:D}", product.EndDate);

// Console.WriteLine("Ingrese el precio del producto:");
// product.Price = decimal.Parse(Console.ReadLine() ?? string.Empty);
// Console.WriteLine("Precio: {0:C}", product.Price);

product.StartDate = DateTime.Parse("01/01/2011 00:01:00");
product.EndDate = DateTime.Parse("03-14-2026 20:00:24");

Console.WriteLine($"La fecha en EEUU: {product.StartDate.ToLocalTime().ToString("G", new CultureInfo("en-US"))}");
Console.WriteLine($"La fecha en EEUU: {product.EndDate.ToLocalTime().ToString("G", new CultureInfo("en-US"))}");
Console.WriteLine();

Console.WriteLine($"La fecha en España: {product.StartDate.ToLocalTime().ToString("G", new CultureInfo("es-ES"))}");
Console.WriteLine($"La fecha en España: {product.EndDate.ToLocalTime().ToString("G", new CultureInfo("es-ES"))}");
Console.WriteLine();


Console.WriteLine($"La fecha en Canadá: {TimeZoneInfo.ConvertTime(product.StartDate, canadaTimeZone).ToString("G", new CultureInfo("en-CA"))}");
Console.WriteLine($"La fecha en Canadá: {TimeZoneInfo.ConvertTime(product.EndDate, canadaTimeZone).ToString("G", new CultureInfo("en-CA"))}");
Console.WriteLine();


Console.WriteLine($"La fecha en Perú: {product.StartDate.ToLocalTime().ToString("G", new CultureInfo("es-PE"))}");
Console.WriteLine($"La fecha en Perú: {product.EndDate.ToLocalTime().ToString("G", new CultureInfo("es-PE"))}");
Console.WriteLine();

// Console.WriteLine("La cantidad de caracteres de la propiedad Name son: {0}", product.Name?.Length ?? 0);

// var tiempo = product.EndDate - product.StartDate;

// Console.WriteLine("La fecha de vigencia en días es: {0}", tiempo.TotalDays);
// Console.WriteLine("La fecha de vigencia en horas es: {0}", tiempo.TotalHours);

Console.WriteLine(product.StartDate);
Console.WriteLine(product.EndDate);