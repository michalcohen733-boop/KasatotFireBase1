namespace KasatotFireBase.Views;
using KasatotFireBase.ViewModels;

public partial class AdminView : ContentPage
{
    public AdminView(AdminViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}