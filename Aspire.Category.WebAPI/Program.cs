using Aspire.Category.WebAPI.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddNpgsqlDbContext<ApplicationDbContext>("CategoryDb");


builder.AddServiceDefaults();


var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/update-database",(ApplicationDbContext dbContext) =>
{
    dbContext.Database.Migrate();
    return Results.Ok("Database updated");
});

app.MapDefaultEndpoints();

app.Run();
