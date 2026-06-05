using Keeply.ViewModels.Auth;
using Keeply.ViewModels.Inventory;
using Microsoft.Extensions.DependencyInjection;

namespace Keeply.ViewModels
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddViewModels(this IServiceCollection services)
        {
            services.AddTransient<SignUpViewModel>();
            services.AddTransient<SignInViewModel>();
            services.AddTransient<ProfileViewModel>();
            services.AddTransient<InventoryViewModel>();
            services.AddTransient<AddProductViewModel>();
            services.AddTransient<EditProductViewModel>();
            services.AddTransient<MainDashboardViewModel>();
            services.AddTransient<ShopListViewModel>();
            return services;
        }
    }
}
