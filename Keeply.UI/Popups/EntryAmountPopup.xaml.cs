using CommunityToolkit.Maui.Views;

namespace Keeply.UI.Popups;
public partial class EntryAmountPopup : Popup<double>
{
    public string StringMeasure { get; set; }
    public EntryAmountPopup(string stringMeasure)
    {
        StringMeasure = stringMeasure; 
        BindingContext = this;
        InitializeComponent();
    }

    private async void OnOkClicked(object sender, EventArgs e)
    {
        if (Double.TryParse(AmountEntry.Text, out double val) && val > 0)
        {
            await CloseAsync(Double.Parse(AmountEntry.Text));
        }
        else ErrorLabel.IsVisible = true;
    }
}