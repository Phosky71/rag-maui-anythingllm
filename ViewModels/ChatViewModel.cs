using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RagMauiApp.Models;
using RagMauiApp.Services;

namespace RagMauiApp.ViewModels;

public partial class ChatViewModel : ObservableObject
{
    private readonly IAnythingLlmService _rag;
    private readonly ISettingsService _settings;
    private string? _sessionId;

    [ObservableProperty] private ObservableCollection<ChatMessage> _messages = new();
    [ObservableProperty] private ObservableCollection<Workspace> _workspaces = new();
    [ObservableProperty] private Workspace? _selectedWorkspace;
    [ObservableProperty] private string _userInput = string.Empty;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private bool _isChatMode = true; // true=chat, false=query
    [ObservableProperty] private string _systemPrompt = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ChatViewModel(IAnythingLlmService rag, ISettingsService settings)
    {
        _rag = rag;
        _settings = settings;
        _systemPrompt = settings.DefaultSystemPrompt;
        _sessionId = Guid.NewGuid().ToString("N");
    }
    
    

    [RelayCommand]
    public async Task LoadWorkspacesAsync()
    {
        try
        {
            var list = await _rag.GetWorkspacesAsync();
            Workspaces.Clear();
            foreach (var w in list) Workspaces.Add(w);
            if (Workspaces.Count > 0) SelectedWorkspace = Workspaces[0];
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
    }

    [RelayCommand]
    public async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(UserInput) || SelectedWorkspace == null) return;
        var text = UserInput.Trim();
        UserInput = string.Empty;
        Messages.Add(new ChatMessage { Role = "user", Content = text });
        IsBusy = true;
        try
        {
            var mode = IsChatMode ? "chat" : "query";
            var sid = IsChatMode ? _sessionId : null;
            var resp = await _rag.ChatAsync(SelectedWorkspace.Slug, text, mode, sid);
            if (resp.HasError)
            {
                Messages.Add(new ChatMessage { Role = "assistant", Content = $"[Error] {resp.Error}" });
            }
            else
            {
                Messages.Add(new ChatMessage
                {
                    Role = "assistant",
                    Content = resp.TextResponse,
                    Sources = resp.Sources
                });
            }
        }
        catch (Exception ex)
        {
            Messages.Add(new ChatMessage { Role = "assistant", Content = $"[Excepcion] {ex.Message}" });
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    public void ClearHistory()
    {
        Messages.Clear();
        _sessionId = Guid.NewGuid().ToString("N");
        StatusMessage = "Historial limpiado.";
    }

    [RelayCommand]
    public void SaveSystemPrompt()
    {
        _settings.DefaultSystemPrompt = SystemPrompt;
        _settings.Save();
        StatusMessage = "System prompt guardado.";
    }
}