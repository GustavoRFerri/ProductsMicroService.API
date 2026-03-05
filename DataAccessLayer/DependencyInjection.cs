using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductsMicroService.API.DataAccessLayer.Repositories;
using ProductsMicroService.API.DataAccessLayer.RepositoryContracts;

namespace ProductsMicroService.API.DataAccessLayer;


public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<Context.ApplicationDbContext>(options =>
        {
            options.UseMySQL(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IProductsRepository, ProductsRepository>();   


        return services;
    }
}
