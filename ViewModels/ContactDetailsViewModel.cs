using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactManagerApp.Models;
using ContactManagerApp.Services;

namespace ContactManagerApp.ViewModels;

public partial class ContactDetailsViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private ContactItem? _contact;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string phoneNumber = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private bool isEditing;

    public ContactDetailsViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    public void LoadContact(ContactItem contact)
    {
        _contact = contact;
        Name = contact.Name;
        Email = contact.Email;
        PhoneNumber = contact.PhoneNumber;
        Description = contact.Description;
        IsEditing = false;
    }

    [RelayCommand]
    private void Edit()
    {
        IsEditing = true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (_contact is null)
        {
            return;
        }

        _contact.Name = Name.Trim();
        _contact.Email = Email.Trim();
        _contact.PhoneNumber = PhoneNumber.Trim();
        _contact.Description = Description.Trim();
        IsEditing = false;

        await _navigationService.GoBackAsync();
    }

    [RelayCommand]
    private Task BackAsync()
    {
        return _navigationService.GoBackAsync();
    }
}
