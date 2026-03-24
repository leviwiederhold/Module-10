using ContactManagerApp.Views;

namespace ContactManagerApp;

public partial class App : Application
{
	private readonly AddContactPage _addContactPage;

	public App(AddContactPage addContactPage)
	{
		InitializeComponent();
		_addContactPage = addContactPage;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new NavigationPage(_addContactPage));
	}
}
