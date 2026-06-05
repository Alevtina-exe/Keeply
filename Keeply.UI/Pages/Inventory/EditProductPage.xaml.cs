
using Keeply.ViewModels.Inventory;

namespace Keeply.UI.Pages.Inventory;

public partial class EditProductPage : ContentPage
{
	public EditProductPage(EditProductViewModel viewModel)
	{
		BindingContext = viewModel;
		InitializeComponent();
	}
}