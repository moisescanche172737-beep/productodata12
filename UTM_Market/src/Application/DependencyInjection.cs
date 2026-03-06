using Microsoft.Extensions.DependencyInjection;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Product Use Cases
        services.AddScoped<ICreateProductUseCase, CreateProductUseCaseImpl>();
        services.AddScoped<IFindProductsUseCase, FindProductsUseCaseImpl>();
        services.AddScoped<IGetAllProductsUseCase, GetAllProductsUseCaseImpl>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCaseImpl>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductStockUseCase, UpdateProductStockUseCaseImpl>();
        services.AddScoped<IGetProductCountUseCase, GetProductCountUseCaseImpl>();

        // Sale Use Cases
        services.AddScoped<ICreateSaleUseCase, CreateSaleUseCaseImpl>();
        services.AddScoped<IFindSalesUseCase, FindSalesUseCaseImpl>();
        services.AddScoped<IGetAllSalesUseCase, GetAllSalesUseCaseImpl>();
        services.AddScoped<IGetSaleByIdUseCase, GetSaleByIdUseCaseImpl>();
        services.AddScoped<IUpdateSaleStatusUseCase, UpdateSaleStatusUseCaseImpl>();

        // Customer Use Cases
        services.AddScoped<ICreateCustomerUseCase, CreateCustomerUseCaseImpl>();
        services.AddScoped<IFindCustomersUseCase, FindCustomersUseCaseImpl>();
        services.AddScoped<IGetAllCustomersUseCase, GetAllCustomersUseCaseImpl>();
        services.AddScoped<IGetCustomerByIdUseCase, GetCustomerByIdUseCaseImpl>();
        services.AddScoped<IGetCustomerByEmailUseCase, GetCustomerByEmailUseCaseImpl>();
        services.AddScoped<IUpdateCustomerUseCase, UpdateCustomerUseCaseImpl>();
        services.AddScoped<IUpdateCustomerStatusUseCase, UpdateCustomerStatusUseCaseImpl>();

        return services;
    }
}
