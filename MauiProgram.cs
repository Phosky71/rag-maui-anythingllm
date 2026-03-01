using Microsoft.Extensions.Logging;
using RagMauiApp.Services;
using RagMauiApp.ViewModels;
using RagMauiApp.Views;

namespace RagMauiApp;

public static class MauiProgram
{
    public static IServiceProvider Services { get; private set; } = null!;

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

        // 1. Servicios
        builder.Services.AddSingleton<HttpClient>(_ => new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(60)
        });
        builder.Services.AddSingleton<ISettingsService, SettingsService>();
        builder.Services.AddSingleton<IAnythingLlmService, AnythingLlmService>();

        // 2. ViewModels
        builder.Services.AddTransient<ChatViewModel>();
        builder.Services.AddTransient<SettingsViewModel>();
        builder.Services.AddTransient<WorkspacesViewModel>();
        builder.Services.AddTransient<DocumentsViewModel>();

        // 3. Páginas
        builder.Services.AddTransient<ChatPage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<WorkspacesPage>();
        builder.Services.AddTransient<DocumentsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();
        Services = app.Services;
        return app;
    }
}