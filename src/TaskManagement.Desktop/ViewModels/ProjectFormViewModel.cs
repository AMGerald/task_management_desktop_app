using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Projects;

namespace TaskManagement.Desktop.ViewModels;

public sealed partial class ProjectFormViewModel : ObservableObject, INavigationAware
{
    private readonly IProjectsApiClient _projectsApiClient;
    private readonly INavigationService _navigationService;

    private int? _projectId;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private ProjectType _selectedType = ProjectType.Personal;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    public bool IsEditMode => _projectId is not null;

    public string HeaderText => IsEditMode ? "Editar proyecto" : "Nuevo proyecto";

    public IReadOnlyList<ProjectType> ProjectTypeOptions { get; } = Enum.GetValues<ProjectType>();

    public ProjectFormViewModel(IProjectsApiClient projectsApiClient, INavigationService navigationService)
    {
        _projectsApiClient = projectsApiClient;
        _navigationService = navigationService;
    }

    public void OnNavigatedTo(object parameter)
    {
        _projectId = (int)parameter;
        OnPropertyChanged(nameof(IsEditMode));
        OnPropertyChanged(nameof(HeaderText));
        _ = LoadAsync(_projectId.Value);
    }

    private async Task LoadAsync(int projectId)
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var project = await _projectsApiClient.GetProjectByIdAsync(projectId);
            Title = project.Title;
            Description = project.Description;
            SelectedType = project.Type;
        }
        catch (ApiException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception)
        {
            ErrorMessage = "No se pudo conectar con el servidor.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Description))
        {
            ErrorMessage = "El título y la descripción son obligatorios.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            if (IsEditMode)
            {
                await _projectsApiClient.UpdateProjectAsync(_projectId!.Value, new UpdateProjectRequest(Title, Description, SelectedType));
                _navigationService.NavigateTo<ProjectDetailViewModel>(_projectId.Value);
            }
            else
            {
                await _projectsApiClient.CreateProjectAsync(new CreateProjectRequest(Title, Description, SelectedType));
                _navigationService.NavigateTo<ProjectsListViewModel>();
            }
        }
        catch (ApiException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception)
        {
            ErrorMessage = "No se pudo conectar con el servidor.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        if (IsEditMode)
            _navigationService.NavigateTo<ProjectDetailViewModel>(_projectId!.Value);
        else
            _navigationService.NavigateTo<ProjectsListViewModel>();
    }
}
