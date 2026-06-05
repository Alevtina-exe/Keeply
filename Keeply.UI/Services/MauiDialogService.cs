using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Extensions;
using Keeply.Core.Interfaces.Services;
using Keeply.UI.Popups;
using Keeply.ViewModels.Inventory;
using System.Runtime.InteropServices;

namespace Keeply.UI.Services
{
    public class MauiDialogService : IDialogService
    {
        public async Task<double> ShowEntryPopupAsync(string stringMeasure)
        {
            var popup = new EntryAmountPopup(stringMeasure);
            IPopupResult<double> result = await Shell.Current.CurrentPage.ShowPopupAsync<double>(popup);
            return result?.Result ?? 0;
        }

        public async Task ShowToastAsync(string message)
        {
            try
            {
                await Toast.Make(message, ToastDuration.Short).Show();
            }
            catch (COMException)
            {
                await Shell.Current.CurrentPage.DisplayAlertAsync("Внимание", message, "ОК");
            }
        }

        public async Task ShowEntryInventoryItemsPopupAsync(object bindingContext)
        {
            if(bindingContext is EntryInventoryItemsViewModel vm)
            {
                var popup = new EntryInventoryItemsPopup(vm);
                await Shell.Current.CurrentPage.ShowPopupAsync(popup);
            }
        }

        public async Task<bool> DisplayAlertAsync(string header, string message, string accept, string cancel)
        {
            return await Shell.Current.DisplayAlertAsync(header, message, accept, cancel);
        }
    }
}
