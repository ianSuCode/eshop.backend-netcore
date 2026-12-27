using Eshop.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

// Resets the database to the sample data. Uses the same connection settings as Eshop.Api
// (Eshop.Api/appsettings.json, overridable with environment variables such as ConnectionStrings__SqlServer).
// Work from the Eshop.Api folder so a relative SQLite path points at the API's database file
var apiFolder = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "Eshop.Api"));
if (Directory.Exists(apiFolder)) Directory.SetCurrentDirectory(apiFolder);

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var options = new DbContextOptionsBuilder<EshopDbContext>();
DatabaseSetup.Configure(options, configuration);

using var dbContext = new EshopDbContext(options.Options);
dbContext.Database.EnsureCreated();
SeedData.Reset(dbContext);
Console.WriteLine("Seed data imported.");
