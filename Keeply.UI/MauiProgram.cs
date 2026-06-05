using CommunityToolkit.Maui;
using Keeply.Core.Interfaces.Services;
using Keeply.Data;
using Keeply.Data.Services;
using Keeply.UI.Pages;
using Keeply.UI.Pages.Auth;
using Keeply.UI.Pages.Inventory;
using Keeply.UI.Services;
using Keeply.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using Supabase;
using System.Reflection;


namespace Keeply.UI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.Services.AddRemoteDatabaseInfrastructure()
                .AddLocalDatabaseInfrastructure()
                .AddHybridDatabaseInfrastructure()
                .AddViewModels();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("InterTight-Bold.ttf", "InterTightBold");
                    fonts.AddFont("InterTight-Regular.ttf", "InterTightRegular");
                    fonts.AddFont("InterTight-ExtraBold.ttf", "InterTightExtrabold");
                    fonts.AddFont("InterTight-SemiBold.ttf", "InterTightSemibold");
                });

            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream("Keeply.UI.appsettings.json");

            var config = new ConfigurationBuilder()
                .AddJsonStream(stream)
                .Build();
            builder.Configuration.AddConfiguration(config);

            builder.Services.AddSingleton<ILocalCacheService, MauiPreferencesCacheService>()
                .AddSingleton<INetworkService, MauiNetworkService>()
                .AddSingleton<IDialogService, MauiDialogService>()
                .AddSingleton<IFileService, MauiFileService>()
                .AddSingleton<IMessageService, MauiMessageService>()
                .AddSingleton<INavigationService, MauiNavigationService>()
                .AddSingleton<INotificationPlatformService, NotificationPlatformService>()
                .AddSingleton<ISecureStorageService, MauiSecureStorageService>();

            builder.Services.AddTransient<SignUpPage>()
                .AddTransient<SignInPage>()
                .AddTransient<WelcomePage>()
                .AddTransient<MainDashboardPage>()
                .AddTransient<ProfileView>()
                .AddTransient<InventoryView>()
                .AddTransient<AddProductPage>()
                .AddTransient<EditProductPage>()
                .AddTransient<ShopListView>()
                .AddSingleton<SupabaseSessionHandler>();
            builder.Services.AddSingleton(sp =>
            {
                var configuration = sp.GetRequiredService<IConfiguration>();
                var handler = sp.GetRequiredService<SupabaseSessionHandler>();

                string url = configuration?["Supabase:Url"] ?? String.Empty;
                string key = configuration?["Supabase:Key"] ?? String.Empty;

                var options = new SupabaseOptions
                {
                    AutoRefreshToken = true,
                    AutoConnectRealtime = true,
                    SessionHandler = handler
                };

                var client = new Client(url, key, options);
                Task.Run(async () => await client.InitializeAsync());
                return client; 
            });
            

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
