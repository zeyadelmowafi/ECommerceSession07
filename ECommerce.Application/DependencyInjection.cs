using ECommerce.Application.Contracts;
using ECommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using ECommerce.Application.Mapping;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddAutoMapper(_ => { }, typeof(ProductMappingProfile).Assembly);
        services.Configure<UrlSettings>(configuration.GetSection("UrlSettings"));
        return services;
    }
}
