using System.Text.Json.Serialization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TeachingInventory.API;
using TeachingInventory.Infrastructure.Data;
using TeachingInventory.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<InventoryExceptionHandler>();

var configuredPath = builder.Configuration["Inventory:DatabasePath"] ?? "Data/teaching-inventory.db";
var databasePath = Path.GetFullPath(configuredPath, builder.Environment.ContentRootPath);
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = databasePath,
    ForeignKeys = true
}.ToString();

builder.Services.AddDbContext<InventoryDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<RoomRepository>();
builder.Services.AddScoped<AssetRepository>();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    await context.Database.EnsureCreatedAsync();
}

app.Logger.LogInformation("SQLite: {DatabasePath}", databasePath);
await app.RunAsync();
