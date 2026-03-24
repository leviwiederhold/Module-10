using ContactManagerApp.Models;
using System.Collections.ObjectModel;

namespace ContactManagerApp.Services;

public class ContactStore
{
    public ObservableCollection<ContactItem> Contacts { get; } = new();
}
