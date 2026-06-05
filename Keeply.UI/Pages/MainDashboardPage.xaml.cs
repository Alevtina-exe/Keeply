using Keeply.ViewModels;

namespace Keeply.UI.Pages;

public partial class MainDashboardPage : ContentPage
{
	public MainDashboardPage(MainDashboardViewModel viewModel)
	{
		BindingContext = viewModel;
		InitializeComponent();
    }
}