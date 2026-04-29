using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Biblioteca.Services
{
    public class MauiNavigationService : INavigationService
    {
        public Task GoToAsync(string route, IDictionary<string, object> parameters = null)
        {
            return parameters != null 
                ? Shell.Current.GoToAsync(route, parameters) 
                : Shell.Current.GoToAsync(route);
        }

        public Task GoBackAsync() => Shell.Current.GoToAsync("..");

        public Task GoToRootAsync() => Shell.Current.GoToAsync("//home");
    }
}
