using Keeply.ViewModels.Auth;

namespace Keeply.UI.Pages.Auth;

public partial class SignUpPage : ContentPage
{
    public SignUpPage(SignUpViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }


}