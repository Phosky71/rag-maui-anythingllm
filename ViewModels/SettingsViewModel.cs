using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RagMauiApp.Services;

namespace RagMauiApp.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settings;

    [ObservableProperty] private string _anythingLlmUrl = string.Empty;
    [ObservableProperty] private string _apiKey = string.Empty;
    [ObservableProperty] private string _defaultSystemPrompt = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private string _lmStudioUrl = string.Empty;
    [ObservableProperty] private string _defaultMode = "chat";

    public SettingsViewModel(ISettingsService settings)
    {
        _settings = settings;
        Load();
    }

    private void Load()
    {
        AnythingLlmUrl = _settings.AnythingLlmUrl;
        ApiKey = _settings.ApiKey;
        DefaultSystemPrompt = _settings.DefaultSystemPrompt;
    }
    
    [RelayCommand]
    public void SaveSettings()
    {
        _settings.AnythingLlmUrl = AnythingLlmUrl.Trim();
        _settings.ApiKey = ApiKey.Trim();
        _settings.DefaultSystemPrompt = DefaultSystemPrompt;
        _settings.Save();
        
        StatusMessage = "Configuración guardada correctamente.";
    }

    [RelayCommand]
    public void Reset()
    {
        Load();
        StatusMessage = "Configuración restaurada.";
    }
}