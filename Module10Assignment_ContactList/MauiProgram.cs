using Module10Assignment_ContactList.ViewModels;
using Module10Assignment_ContactList.Views;
using Microsoft.Extensions.Logging;

namespace Module10Assignment_ContactList;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif
        builder.Services.AddSingleton<ContactViewModel>();
        builder.Services.AddTransient<AddContactViewModel>();
        builder.Services.AddSingleton<ContactsPage>();
        builder.Services.AddTransient<AddContactPage>();
        builder.Services.AddTransient<ContactDetailsPage>();

        return builder.Build();
    }
}