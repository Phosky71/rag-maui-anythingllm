using RagMauiApp.ViewModels;
using RagMauiApp.Models;

namespace RagMauiApp.Views;

public partial class WorkspacesPage : ContentPage
{
    private readonly WorkspacesViewModel _vm;

    public WorkspacesPage(WorkspacesViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadWorkspacesAsync();
    }

    // EVENTO 1: Cuando el ratón pasa por encima en Windows (Hover) o se hace clic
    // Seleccionamos automáticamente el elemento para que SelectedWorkspace no sea null
    private void OnPointerEntered(object sender, PointerEventArgs e)
    {
        if (sender is Frame frame && frame.BindingContext is Workspace workspace)
        {
            _vm.SelectedWorkspace = workspace;
        }
    }

    // EVENTO 2: Cuando se hace swipe en Android/iOS (Aquí el CommandParameter sí funciona)
    private void OnRenameClicked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is Workspace workspace)
        {
            _ = _vm.RenameWorkspaceAsync(workspace);
        }
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is Workspace workspace)
        {
            _ = _vm.DeleteWorkspaceAsync(workspace);
        }
    }

    // EVENTO 3: Cuando se pulsa el Menú Contextual en Windows
    // Usamos directamente el que marcamos con el ratón al pasar por encima
    private void OnMenuRenameClicked(object sender, EventArgs e)
    {
        if (_vm.SelectedWorkspace != null)
        {
            _ = _vm.RenameWorkspaceAsync(_vm.SelectedWorkspace);
        }
        else
        {
            _vm.StatusMessage = "No se ha podido seleccionar. Haz clic normal antes del clic derecho.";
        }
    }

    private void OnMenuDeleteClicked(object sender, EventArgs e)
    {
        if (_vm.SelectedWorkspace != null)
        {
            _ = _vm.DeleteWorkspaceAsync(_vm.SelectedWorkspace);
        }
        else
        {
            _vm.StatusMessage = "No se ha podido seleccionar. Haz clic normal antes del clic derecho.";
        }
    }
}
