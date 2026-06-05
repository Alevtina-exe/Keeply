using Keeply.ViewModels.Auth;

namespace Keeply.UI.Pages.Auth;

public partial class SignInPage : ContentPage
{
	public SignInPage(SignInViewModel viewModel)
	{
		BindingContext = viewModel;
		InitializeComponent();
	}
}