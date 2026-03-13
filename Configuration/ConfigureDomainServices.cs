using Application.Services;
using Application.UseCase.TodoUseCase;
using Core.Interfaces;
using Domain;
using Domain.Interfaces;
using Infrastructure.Cache;
using Infrastructure.Data;
using Infrastructure.Logging;
using Infrastructure.Repositories;
using Infrastructure.Services;
using UseCase.Interfaces;

namespace TodoListLegend.Configuration
{
    public static class ConfigureDomainServices
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Đăng ký Repository
            services.AddScoped(typeof(IReadRepository<>), typeof(EfRepository<>));
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

            // Đăng ký Logger
            services.AddScoped(typeof(IAppLogger<>), typeof(LoggingAdapter<>));
            services.AddScoped<IUnitOfWork, EfUnitOfWork>();

            // Đăng ký Cache
            var redisConnectionString = configuration["Redis:ConnectionString"];
            if (!string.IsNullOrWhiteSpace(redisConnectionString))
            {
                services.AddStackExchangeRedisCache(options =>
                {
                    options.Configuration = redisConnectionString;
                    options.InstanceName = "TodoListLegend:"; // instance name để phân biệt với các ứng dụng khác nếu cùng dùng Redis
                });
                services.AddSingleton(typeof(ICache<>), typeof(RedisCacheAdapter<>));
            }
            else
            {
                services.AddMemoryCache();
                // nếu sau dùng redis thì chỉ cần thay đổi ở đây mà không ảnh hưởng đến các phần khác của code
                services.AddSingleton(typeof(ICache<>), typeof(MemoryCacheAdapter<>));
            }

            // Đăng ký UriComposer với CatalogSettings từ cấu hình
            var catalogSettings = configuration.Get<CatalogSettings>() ?? new CatalogSettings();
            services.AddSingleton<IUriComposer>(new UriComposer(catalogSettings));

            // Tự động scan và đăng ký tất cả UseCase trong Application assembly
            var applicationAssembly = typeof(BaseUseCase<>).Assembly;// Lấy tất cả các loại kết thúc bằng "UseCase" và không phải là abstract hoặc interface
            var useCaseTypes = applicationAssembly.GetTypes() // Lấy tất cả các loại trong assembly
                .Where(t => t.Name.EndsWith("UseCase") && t is { IsAbstract: false, IsInterface: false }); // Lọc các loại kết thúc bằng "UseCase"
                                                                                                           // và không phải là abstract hoặc interface

            foreach (var useCase in useCaseTypes)
            {
                services.AddScoped(useCase);
            }

            // email sender phải transient vì nó có thể chứa state như SMTP client,
            // nếu để scoped hoặc singleton có thể bị lỗi khi nhiều request cùng sử dụng một instance
            services.AddTransient<IEmailSender, EmailSender>();

            return services;
        }
    }
}
