using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductsMicroService.API.BusinessLogicLayer.Mappers;
using ProductsMicroService.API.BusinessLogicLayer.ServiceContracts;
using ProductsMicroService.API.BusinessLogicLayer.Services;
using ProductsMicroService.API.BusinessLogicLayer.Validators;


namespace ProductsMicroService.API.BusinessLogicLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(ProductAddRequestToProductMappingProfile).Assembly);
        services.AddAutoMapper(typeof(ProductToProductResponseMappingProfile).Assembly);
        services.AddAutoMapper(typeof(ProductUpdateRequestToProductMappingProfile).Assembly);

        services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();

        services.AddScoped<IProductsService, ProductsService>();


        return services;
    }
}