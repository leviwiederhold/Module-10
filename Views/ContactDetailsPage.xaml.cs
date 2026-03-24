using ContactManagerApp.ViewModels;

namespace ContactManagerApp.Views;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsViewModel ViewModel { get; }

    public ContactDetailsPage(ContactDetailsViewModel viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        BindingContext = ViewModel;
    }
}
