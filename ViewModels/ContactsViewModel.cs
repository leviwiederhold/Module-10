using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactManagerApp.Models;
using ContactManagerApp.Services;
using System.Collections.ObjectModel;

namespace ContactManagerApp.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    public ObservableCollection<ContactItem> Contacts { get; }

    [ObservableProperty]
    private ContactItem? selectedContact;

    public ContactsViewModel(ContactStore contactStore, INavigationService navigationService)
    {
        Contacts = contactStore.Contacts;
        _navigationService = navigationService;
    }

    partial void OnSelectedContactChanged(ContactItem? value)
    {
        if (value is null)
        {
            return;
        }

        _ = OpenDetailsAsync(value);
    }

    [RelayCommand]
    private Task AddContactAsync()
    {
        return _navigationService.NavigateToAddContactAsync();
    }

    private async Task OpenDetailsAsync(ContactItem contact)
    {
        await _navigationService.NavigateToContactDetailsAsync(contact);
        SelectedContact = null;
    }
}
