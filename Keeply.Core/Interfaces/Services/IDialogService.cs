namespace Keeply.Core.Interfaces.Services
{
    public interface IDialogService
    {
        Task<double> ShowEntryPopupAsync(string stringMeasure);
        Task ShowToastAsync(string message);
        Task ShowEntryInventoryItemsPopupAsync(object bindingContext);
        Task<bool> DisplayAlertAsync(string header, string message, string accept, string cancel);
    }
}
