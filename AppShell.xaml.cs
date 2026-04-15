using KasatotFireBase.ViewModels;
using KasatotFireBase.Views;

namespace KasatotFireBase
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            BindingContext = new AppShellViewModel();

            Routing.RegisterRoute(nameof(UserDetailsView), typeof(UserDetailsView));
            Routing.RegisterRoute(nameof(AdminView), typeof(AdminView));
            Routing.RegisterRoute(nameof(UsersListView), typeof(UsersListView));
        }
    }
}
