using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactManagerApp.Models;
using ContactManagerApp.Services;

namespace ContactManagerApp.ViewModels;

public partial class AddContactViewModel : ObservableObject
{
    private readonly ContactStore _contactStore;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phoneNumber = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private string validationMessage = string.Empty;

    public AddContactViewModel(ContactStore contactStore, INavigationService navigationService)
    {
        _contactStore = contactStore;
        _navigationService = navigationService;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email))
        {
            ValidationMessage = "Name and email are required.";
            return;
        }

        _contactStore.Contacts.Add(new ContactItem
        {
            Name = Name.Trim(),
            Email = Email.Trim(),
            PhoneNumber = PhoneNumber.Trim(),
            Description = Description.Trim()
        });

        Name = string.Empty;
        Email = string.Empty;
        PhoneNumber = string.Empty;
        Description = string.Empty;
        ValidationMessage = string.Empty;

        await _navigationService.NavigateToContactsAsync();
    }
}
