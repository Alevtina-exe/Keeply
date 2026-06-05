using Keeply.Core.Interfaces.Repositories;
using Keeply.Core.Interfaces.Services;

namespace Keeply.UI
{
    public partial class App : Application
    {
        private readonly ILocalCacheService _localCacheService;
        public App(ILocalCacheService localCacheService, IUserRepository userRepository)
        {
            InitializeComponent();
            _localCacheService = localCacheService;
            if(_localCacheService.IsUserLoggedIn()) userRepository.RecoverSession();
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell(_localCacheService));
        }

    }
}