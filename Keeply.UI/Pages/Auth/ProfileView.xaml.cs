using Keeply.ViewModels.Auth;
using Keeply.ViewModels.Containers;

namespace Keeply.UI.Pages.Auth;

public partial class ProfileView : ContentView
{
	public ProfileView()
	{
		InitializeComponent();
	}
    private void ProfileViewLoaded(object sender, EventArgs e)
    {
        if (BindingContext is PageContainer pc)
        {
            BindingContext = (ProfileViewModel)pc.ViewModel;
        }
    }
}