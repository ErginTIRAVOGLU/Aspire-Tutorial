using System.Text.Json;
using Aspire.Product.WebAPI.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

var builder = WebApplication.CreateBuilder(args);

builder.AddSqlServerDbContext<ApplicationDbContext>("ProductDb");

builder.AddRedisDistributedCache("Cache");

builder.AddRabbitMQClient("RabbitMQ");

builder.AddServiceDefaults();

var app = builder.Build();

 

app.MapGet("/", () => "Hello World!");

app.MapGet("/getall", (IDistributedCache cache) => {

     List<Product>? res; 
     var resString = cache.GetString("products");
     if (resString is null || resString == "[]")
    {
        res = Product.Products;
        cache.SetString("products", JsonSerializer.Serialize(res));
    }
    else
    {
        res = JsonSerializer.Deserialize<List<Product>>(resString);
    }
    return Results.Ok(res);
});

app.MapGet("/seed-data", () =>
{
    Product.SeedDataProduct();
    return Results.Ok("Data Seeded");
});

app.MapGet("/update-database",(ApplicationDbContext dbContext) =>
{
    dbContext.Database.Migrate();
    return Results.Ok("Database updated");
});

app.MapDefaultEndpoints();

app.Run();
