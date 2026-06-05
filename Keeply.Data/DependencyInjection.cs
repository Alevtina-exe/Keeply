using Keeply.Data.DataSources;
using Keeply.Data.Repositories;
using Keeply.Data.Services;
using Microsoft.Extensions.DependencyInjection;
using Supabase;

namespace Keeply.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddRemoteDatabaseInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IRemoteInventoryDataSource, RemoteInventoryDataSource>();
        services.AddSingleton<IRemoteShopListDataSource, RemoteShopListDataSource>();
        services.AddSingleton<IRemoteProductDataSource, RemoteProductDataSource>();
        services.AddScoped<IUserRepository, RemoteUserRepository>();
        return services;
    }
    public static IServiceCollection AddLocalDatabaseInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ILocalInventoryDataSource, LocalInventoryDataSource>();
        services.AddSingleton<ILocalShopListDataSource, LocalShopListDataSource>();
        services.AddSingleton<ILocalProductDataSource, LocalProductDataSource>();
        services.AddSingleton<ILocalNotificationDataSource, LocalNotificationDataSource>();
        return services;
    }
    public static IServiceCollection AddHybridDatabaseInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IShopListRepository, ShopListRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        return services;
    }
}