using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class Dependencies
    {
        public static void ConfigureServices(IConfiguration configuration, IServiceCollection serviceCollection)
        {
            bool useOnlyInMemoryDatabase = false;
            if (configuration["UseOnlyInMemoryDatabase"] != null)
            {
                // Cấu hình này có thể được đặt trong appsettings.json hoặc biến môi trường để quyết định sử dụng cơ sở dữ liệu trong bộ nhớ hay không.
                useOnlyInMemoryDatabase = bool.Parse(configuration["UseOnlyInMemoryDatabase"]!);
            }

            if (useOnlyInMemoryDatabase)
            {
                //serviceCollection.AddDbContext<CatalogContext>(c => c.UseInMemoryDatabase("Catalog"));
                //serviceCollection.AddDbContext<AppIdentityDbContext>(options =>
                //    options.UseInMemoryDatabase("Identity"));
            }
            else
            {
                // use real database
                serviceCollection.AddDbContext<CatalogContext>(c =>
                    c.UseNpgsql(configuration.GetConnectionString("CatalogConnection")));
                // identity context
                serviceCollection.AddDbContext<AppIdentityDbContext>(options =>
                    options.UseNpgsql(configuration.GetConnectionString("IdentityConnection")));
            }
        }
    }
}
