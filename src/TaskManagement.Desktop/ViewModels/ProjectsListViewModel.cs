using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Projects;

namespace TaskManagement.Desktop.ViewModels;

public sealed partial class ProjectsListViewModel : ObservableObject
{
    private readonly IProjectsApiClient _projectsApiClient;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    public ObservableCollection<ProjectListItem> Projects { get; } = [];

    public bool HasNoProjects => !IsBusy && ErrorMessage is null && Projects.Count == 0;

    public ProjectsListViewModel(IProjectsApiClient projectsApiClient, INavigationService navigationService)
    {
        _projectsApiClient = projectsApiClient;
        _navigationService = navigationService;

        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var ownedResult = await _projectsApiClient.GetProjectsAsync(owner: true);
            var sharedResult = await _projectsApiClient.GetProjectsAsync(owner: false);

            var combined = ownedResult.Items
                .Concat(sharedResult.Items)
                .DistinctBy(p => p.Id);

            Projects.Clear();
            foreach (var project in combined)
                Projects.Add(project);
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
            OnPropertyChanged(nameof(HasNoProjects));
        }
    }

    [RelayCommand]
    private void OpenProject(ProjectListItem project)
    {
        _navigationService.NavigateTo<ProjectDetailViewModel>(project.Id);
    }

    [RelayCommand]
    private void CreateProject()
    {
        _navigationService.NavigateTo<ProjectFormViewModel>();
    }
}
