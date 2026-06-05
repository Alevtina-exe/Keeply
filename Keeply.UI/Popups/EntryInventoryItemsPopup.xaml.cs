using CommunityToolkit.Maui.Views;
using Keeply.ViewModels.Inventory;

namespace Keeply.UI.Popups;

public partial class EntryInventoryItemsPopup : Popup
{
    EntryInventoryItemsViewModel _viewModel;
	public EntryInventoryItemsPopup(EntryInventoryItemsViewModel vm)
	{
        _viewModel = vm;
		BindingContext = vm;
		InitializeComponent();
        _viewModel.OnRequestClose += ViewModel_OnRequestClose;
    }

    private void ViewModel_OnRequestClose()
    {
        if (BindingContext is EntryInventoryItemsViewModel viewModel)
        {
            _viewModel.OnRequestClose -= ViewModel_OnRequestClose;
        }
        this.CloseAsync();
    }
}