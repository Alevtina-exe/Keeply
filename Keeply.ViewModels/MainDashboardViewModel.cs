using Keeply.ViewModels.Auth;
using Keeply.ViewModels.Containers;
using Keeply.ViewModels.Inventory;
using System.Collections.ObjectModel;

namespace Keeply.ViewModels;

public class MainDashboardViewModel : BaseViewModel
{
    public ShopListViewModel ShopListVM { get; set; }
    public InventoryViewModel InventoryVM { get; }
    public ProfileViewModel ProfileVM { get; }

    public ObservableCollection<PageContainer> Pages { get; }

    public MainDashboardViewModel(InventoryViewModel inventoryViewModel, 
        ProfileViewModel profileViewModel, ShopListViewModel shopListViewModel)
    {
        InventoryVM = inventoryViewModel;
        ProfileVM = profileViewModel;
        ShopListVM = shopListViewModel;
        
        Pages =
        [
            new() { Name = "ShopList", ViewModel = ShopListVM },
            new() { Name = "Inventory", ViewModel = InventoryVM },
            new() { Name = "Profile", ViewModel = ProfileVM }
        ];
    }
}