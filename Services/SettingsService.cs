namespace RagMauiApp.Services;

public class SettingsService : ISettingsService
{
    private const string KeyUrl = "anything_llm_url";
    private const string KeyApiKey = "api_key";
    private const string KeyPrompt = "system_prompt";

    public string AnythingLlmUrl
    {
        get => Preferences.Get(KeyUrl, "http://localhost:3001");
        set => Preferences.Set(KeyUrl, value);
    }

    public string ApiKey
    {
        get => Preferences.Get(KeyApiKey, string.Empty);
        set => Preferences.Set(KeyApiKey, value);
    }

    public string DefaultSystemPrompt
    {
        get => Preferences.Get(KeyPrompt, "Eres un asistente util. Responde solo con informacion de los documentos proporcionados.");
        set => Preferences.Set(KeyPrompt, value);
    }

    public void Save() { /* Preferences persiste automaticamente */ }
}