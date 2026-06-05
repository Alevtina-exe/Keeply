using Keeply.ViewModels.Containers;
using Keeply.ViewModels.Inventory;

namespace Keeply.UI.Pages.Inventory;

public partial class InventoryView : ContentView
{
    private InventoryViewModel _vm;
	public InventoryView()
	{
        InitializeComponent();

    }
    private void InventoryViewLoaded(object sender, EventArgs e)
    {
        if (_vm == null)
        {
            if (BindingContext is PageContainer pc)
            {
                _vm = (InventoryViewModel)pc.ViewModel;
                BindingContext = _vm;
            }
        }
        if (_vm != null && _vm.ExecuteLoadItemsCommand.CanExecute(null))
        {
            _vm.ExecuteLoadItemsCommand.Execute(null);
        }
    }

}