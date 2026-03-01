using RagMauiApp.ViewModels;

namespace RagMauiApp.Views;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsViewModel _vm;

    public SettingsPage() : this(IPlatformApplication.Current!.Services.GetRequiredService<SettingsViewModel>()) { }

    public SettingsPage(SettingsViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
    }
}