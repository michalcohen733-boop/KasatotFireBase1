using CommunityToolkit.Mvvm.ComponentModel;
using KasatotFireBase.Models;
using KasatotFireBase.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace KasatotFireBase.ViewModels
{
    public class AppShellViewModel
    {
        public AppUser CurrentUser => (App.Current as App)?.CurrentUser;

        public bool IsAdmin => CurrentUser?.IsAdmin ?? false;

        public ICommand LogoutCommand { get; }
        public ICommand AdminLoginCommand { get; }
        public ICommand HomeCommand { get; }
        public ICommand AccountPageCommand { get; }

        public AppShellViewModel()
        {
            AdminLoginCommand = new Command(async () => await OpenAdminLogin());
            //AccountPageCommand = new Command(async () => await OpenAccountPage());
            //LogoutCommand = new Command(async () => await Logout());
            HomeCommand = new Command(async () => await GoToHomePage());
            AccountPageCommand = new Command(async () => await GoToAccountPage());
        }
        private async Task OpenAdminLogin()
        {
            await Shell.Current.GoToAsync(nameof(AdminView));
        }

        private async Task GoToAccountPage()
        {
            var user = (App.Current as App)?.CurrentUser;

            if (user != null)
            {
                var parameters = new Dictionary<string, object> { { "selectedUser", user } };
                await Shell.Current.GoToAsync(nameof(UserDetailsView), parameters);
            }
        }
        private async Task GoToHomePage()
        {
            await Shell.Current.GoToAsync($"///{nameof(MainPage)}");
        }


    }
}