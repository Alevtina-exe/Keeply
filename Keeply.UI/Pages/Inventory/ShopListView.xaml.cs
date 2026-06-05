using Keeply.ViewModels.Containers;
using Keeply.ViewModels.Inventory;

namespace Keeply.UI.Pages.Inventory;

public partial class ShopListView : ContentView
{
    private ShopListViewModel _vm;
    public ShopListView()
	{
		InitializeComponent();
	}
    private void ShopListViewLoaded(object sender, EventArgs e)
    {
        if (_vm == null)
        {
            if (BindingContext is PageContainer pc)
            {
                _vm = (ShopListViewModel)pc.ViewModel;
                BindingContext = _vm;
            }
        }
        if (_vm != null && _vm.ExecuteLoadItemsCommand.CanExecute(null))
        {
            _vm.ExecuteLoadItemsCommand.Execute(null);
        }
    }
}