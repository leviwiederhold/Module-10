using ContactManagerApp.Models;
using ContactManagerApp.ViewModels;
using ContactManagerApp.Views;

namespace ContactManagerApp.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task NavigateToAddContactAsync()
    {
        var page = _serviceProvider.GetRequiredService<AddContactPage>();
        return CurrentNavigation.PushAsync(page);
    }

    public Task NavigateToContactsAsync()
    {
        var page = _serviceProvider.GetRequiredService<ContactsPage>();
        return CurrentNavigation.PushAsync(page);
    }

    public Task NavigateToContactDetailsAsync(ContactItem contact)
    {
        var page = _serviceProvider.GetRequiredService<ContactDetailsPage>();
        page.ViewModel.LoadContact(contact);
        return CurrentNavigation.PushAsync(page);
    }

    public Task GoBackAsync()
    {
        return CurrentNavigation.PopAsync();
    }

    private INavigation CurrentNavigation =>
        Application.Current?.Windows.FirstOrDefault()?.Page?.Navigation
        ?? throw new InvalidOperationException("Navigation is not available.");
}
