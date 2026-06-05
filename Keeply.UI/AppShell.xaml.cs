using Keeply.UI.Pages;
using Keeply.UI.Pages.Inventory;
using Keeply.UI.Pages.Auth;
using Keeply.Core.Interfaces.Services;

namespace Keeply.UI
{
    public partial class AppShell : Shell
    {
        private readonly ILocalCacheService _localCacheService;
        public AppShell(ILocalCacheService localCacheService)
        {
            _localCacheService = localCacheService;
            InitializeComponent();
            Routing.RegisterRoute("SignUpPage", typeof(SignUpPage));
            Routing.RegisterRoute("SignInPage", typeof(SignInPage));
            Routing.RegisterRoute("WelcomePage", typeof(WelcomePage));
            Routing.RegisterRoute("AddProductPage", typeof(AddProductPage));
            Routing.RegisterRoute("EditProductPage", typeof(EditProductPage));
            Routing.RegisterRoute("MainDashboardPage", typeof(MainDashboardPage));
        }
        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (_localCacheService.IsUserLoggedIn())
            {
                GoToAsync("//MainDashboardPage");
            }
            else
            {
                GoToAsync("//WelcomePage");
            }
        }
    }
}
