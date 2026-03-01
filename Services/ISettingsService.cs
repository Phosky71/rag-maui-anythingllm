namespace RagMauiApp.Services;

public interface ISettingsService
{
    string AnythingLlmUrl { get; set; }
    string ApiKey { get; set; }
    string DefaultSystemPrompt { get; set; }
    void Save();
}