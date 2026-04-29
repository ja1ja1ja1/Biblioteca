using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Biblioteca.Services
{
    public class MauiDialogService : IDialogService
    {
        public Task ShowAlertAsync(string title, string message, string cancel)
        {
            return Shell.Current.DisplayAlert(title, message, cancel);
        }

        public Task<bool> ShowConfirmAsync(string title, string message, string accept, string cancel)
        {
            return Shell.Current.DisplayAlert(title, message, accept, cancel);
        }
    }
}
