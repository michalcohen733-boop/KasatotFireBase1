using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KasatotFireBase.ViewModels
{
    public class AdminViewModel : ViewModelBase
    {
        public Command GoToUsersListCommand { get; }

        public AdminViewModel()
        {
            GoToUsersListCommand = new Command(async () =>
            {

                await Shell.Current.GoToAsync("UsersListView");
            });
        }

    }
}
