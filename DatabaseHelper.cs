using Microsoft.Extensions.Configuration;

namespace CodingTracker2;
internal class DatabaseHelper
{
    internal static string GetConnectionString()
    {
        string connectionString;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        return connectionString = configuration.GetConnectionString("DefaultConnection");
    }
}
