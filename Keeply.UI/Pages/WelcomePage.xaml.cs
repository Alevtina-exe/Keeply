namespace Keeply.UI.Pages;

public partial class WelcomePage : ContentPage
{
	public WelcomePage()
	{
        BindingContext = this;
		InitializeComponent();

	}

    private async void OnSignUpButtonClicked(object sender, EventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync("SignUpPage");
        }
        catch (Exception ex)
        {
            string errorMessage = ex.Message;
            if (ex.InnerException != null)
                errorMessage += "\n\nInner: " + ex.InnerException.Message;

            await DisplayAlert("Ошибка навигации", errorMessage, "OK");
        }
    }
    private void OnSignInButtonClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("SignInPage");
    }

    private void OnContinueTapped(object sender, TappedEventArgs e)
    {
        Shell.Current.GoToAsync("MainDashboardPage");
    }
}