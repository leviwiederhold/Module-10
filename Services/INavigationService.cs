using ContactManagerApp.Models;

namespace ContactManagerApp.Services;

public interface INavigationService
{
    Task NavigateToAddContactAsync();
    Task NavigateToContactsAsync();
    Task NavigateToContactDetailsAsync(ContactItem contact);
    Task GoBackAsync();
}
