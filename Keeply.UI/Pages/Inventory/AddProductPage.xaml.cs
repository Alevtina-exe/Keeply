using Keeply.ViewModels.Inventory;

namespace Keeply.UI.Pages.Inventory;

public partial class AddProductPage : ContentPage
{
	public AddProductPage(AddProductViewModel viewModel)
	{
		BindingContext = viewModel;
		InitializeComponent();
	}
}