using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Eshop.Data
{
    public static class DatabaseSetup
    {
        /// <summary>
        /// Uses SQL Server when ConnectionStrings:SqlServer is set, otherwise a local SQLite file
        /// (ConnectionStrings:Sqlite, default "Data Source=eshop.db"), so the project runs anywhere.
        /// </summary>
        public static void Configure(DbContextOptionsBuilder options, IConfiguration configuration)
        {
            var sqlServer = configuration.GetConnectionString("SqlServer");
            if (!string.IsNullOrWhiteSpace(sqlServer))
            {
                options.UseSqlServer(sqlServer);
            }
            else
            {
                options.UseSqlite(configuration.GetConnectionString("Sqlite") ?? "Data Source=eshop.db");
            }
        }
    }
}
