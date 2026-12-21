using Microsoft.Extensions.Configuration;

namespace Util
{
    public class PropertyUtil
    {
        public static string GetPropertyString()
        {
            IConfiguration configuration =new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Connection string not found");

            return connectionString;
        }
    }
}