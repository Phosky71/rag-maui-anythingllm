using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RagMauiApp.Models;
using RagMauiApp.Services;

namespace RagMauiApp.ViewModels;

public partial class WorkspacesViewModel : ObservableObject
{
    private readonly IAnythingLlmService _rag;

    [ObservableProperty] private ObservableCollection<Workspace> _workspaces = new();
    [ObservableProperty] private Workspace? _selectedWorkspace;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _newWorkspaceName = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public WorkspacesViewModel(IAnythingLlmService rag)
    {
        _rag = rag;
    }

    [RelayCommand]
    public async Task LoadWorkspacesAsync()
    {
        IsBusy = true;
        StatusMessage = string.Empty;
        try
        {
            var list = await _rag.GetWorkspacesAsync();
            Workspaces.Clear();
            foreach (var w in list) Workspaces.Add(w);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    public async Task CreateWorkspaceAsync()
    {
        if (string.IsNullOrWhiteSpace(NewWorkspaceName)) return;
        IsBusy = true;
        try
        {
            var w = await _rag.CreateWorkspaceAsync(NewWorkspaceName.Trim());
            if (w != null)
            {
                Workspaces.Add(w);
                NewWorkspaceName = string.Empty;
                StatusMessage = $"Workspace '{w.Name}' creado.";
            }
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    public async Task DeleteWorkspaceAsync(Workspace workspace)
    {
        // Usamos el workspace que nos llega por parámetro, no el SelectedWorkspace
        if (workspace == null) return;

        IsBusy = true;
        try
        {
            var ok = await _rag.DeleteWorkspaceAsync(workspace.Slug);
            if (ok) 
            { 
                Workspaces.Remove(workspace); 
                StatusMessage = "Workspace eliminado."; 
            }
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    public async Task RenameWorkspaceAsync(Workspace workspace)
    {
        if (workspace == null) return;

        var newName = await Application.Current.MainPage.DisplayPromptAsync(
            "Renombrar Workspace",
            "Introduce el nuevo nombre:",
            "Guardar",
            "Cancelar",
            "Nuevo nombre",
            -1,
            null,
            workspace.Name);

        if (string.IsNullOrWhiteSpace(newName) || newName == workspace.Name) return;

        IsBusy = true;
        try
        {
            var success = await _rag.UpdateWorkspaceAsync(workspace.Slug, newName.Trim(), workspace.SystemPrompt);
        
            if (success)
            {
                workspace.Name = newName.Trim();
                await LoadWorkspacesAsync(); 
                StatusMessage = $"Workspace renombrado a '{newName}'.";
            }
            else
            {
                StatusMessage = "Error al renombrar el workspace.";
            }
        }
        catch (Exception ex) { StatusMessage = $"Error: {ex.Message}"; }
        finally { IsBusy = false; }
    }

    

}