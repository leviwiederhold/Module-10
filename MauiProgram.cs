using ContactManagerApp.Services;
using ContactManagerApp.ViewModels;
using ContactManagerApp.Views;
using Microsoft.Extensions.Logging;

namespace ContactManagerApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<ContactStore>();
		builder.Services.AddSingleton<INavigationService, NavigationService>();

		builder.Services.AddTransient<AddContactViewModel>();
		builder.Services.AddTransient<ContactsViewModel>();
		builder.Services.AddTransient<ContactDetailsViewModel>();

		builder.Services.AddTransient<AddContactPage>();
		builder.Services.AddTransient<ContactsPage>();
		builder.Services.AddTransient<ContactDetailsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
