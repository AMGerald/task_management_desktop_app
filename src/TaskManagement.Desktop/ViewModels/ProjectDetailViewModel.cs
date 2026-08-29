using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Application.Services;
using TaskManagement.Desktop.Contracts.Projects;
using TaskManagement.Desktop.Contracts.Tasks;
using TaskManagement.Desktop.Contracts.Users;

namespace TaskManagement.Desktop.ViewModels;

public sealed partial class ProjectDetailViewModel : ObservableObject, INavigationAware
{
    private readonly IProjectsApiClient _projectsApiClient;
    private readonly ITasksApiClient _tasksApiClient;
    private readonly IInvitationsApiClient _invitationsApiClient;
    private readonly IUsersApiClient _usersApiClient;
    private readonly SessionManager _sessionManager;
    private readonly INavigationService _navigationService;

    private int _projectId;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private ProjectDetailResult? _project;

    [ObservableProperty]
    private string _inviteEmail = string.Empty;

    [ObservableProperty]
    private string? _inviteMessage;

    [ObservableProperty]
    private bool _isInviting;

    [ObservableProperty]
    private bool _showInviteSuggestions;

    [ObservableProperty]
    private TaskStatusFilterOption _selectedStatusFilterOption = new("Todos", null);

    public ObservableCollection<UserListItem> InviteSuggestions { get; } = [];

    public ObservableCollection<TaskListItem> Tasks { get; } = [];

    public IReadOnlyList<TaskStatusFilterOption> StatusFilterOptions { get; } =
    [
        new TaskStatusFilterOption("Todos", null),
        new TaskStatusFilterOption("Pendiente", TaskItemStatus.Pendiente),
        new TaskStatusFilterOption("En progreso", TaskItemStatus.EnProgreso),
        new TaskStatusFilterOption("Completado", TaskItemStatus.Completado)
    ];

    public bool HasNoTasks => !IsBusy && ErrorMessage is null && Tasks.Count == 0;

    public bool CanInvite => Project is not null
        && Project.Type == ProjectType.Compartido
        && _sessionManager.CurrentSession?.UserId == Project.CreatedById;

    public ProjectDetailViewModel(
        IProjectsApiClient projectsApiClient,
        ITasksApiClient tasksApiClient,
        IInvitationsApiClient invitationsApiClient,
        IUsersApiClient usersApiClient,
        SessionManager sessionManager,
        INavigationService navigationService)
    {
        _projectsApiClient = projectsApiClient;
        _tasksApiClient = tasksApiClient;
        _invitationsApiClient = invitationsApiClient;
        _usersApiClient = usersApiClient;
        _sessionManager = sessionManager;
        _navigationService = navigationService;
    }

    partial void OnInviteEmailChanged(string value)
    {
        if (value.Length < 2)
        {
            InviteSuggestions.Clear();
            ShowInviteSuggestions = false;
            return;
        }

        _ = SearchInviteSuggestionsAsync(value);
    }

    private async Task SearchInviteSuggestionsAsync(string search)
    {
        try
        {
            var result = await _usersApiClient.SearchUsersAsync(search);

            InviteSuggestions.Clear();
            foreach (var user in result.Items)
                InviteSuggestions.Add(user);

            ShowInviteSuggestions = InviteSuggestions.Count > 0;
        }
        catch (Exception)
        {
            // La búsqueda de usuarios para autocompletar es best-effort; un fallo no debe interrumpir al usuario.
        }
    }

    [RelayCommand]
    private void SelectInviteSuggestion(UserListItem user)
    {
        InviteEmail = user.Email;
        InviteSuggestions.Clear();
        ShowInviteSuggestions = false;
    }

    public void OnNavigatedTo(object parameter)
    {
        _projectId = (int)parameter;
        _ = LoadAsync(_projectId);
    }

    private async Task LoadAsync(int projectId)
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Project = await _projectsApiClient.GetProjectByIdAsync(projectId);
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
            OnPropertyChanged(nameof(CanInvite));
        }

        if (Project is not null)
            await LoadTasksAsync(projectId);
    }

    private async Task LoadTasksAsync(int projectId)
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var result = await _tasksApiClient.GetTasksByProjectAsync(projectId, status: SelectedStatusFilterOption.Status);

            Tasks.Clear();
            foreach (var task in result.Items)
                Tasks.Add(task);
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
            OnPropertyChanged(nameof(HasNoTasks));
        }
    }

    partial void OnSelectedStatusFilterOptionChanged(TaskStatusFilterOption value)
    {
        if (Project is not null)
            _ = LoadTasksAsync(_projectId);
    }

    [RelayCommand]
    private void Back()
    {
        _navigationService.NavigateTo<ProjectsListViewModel>();
    }

    [RelayCommand]
    private void Edit()
    {
        if (Project is not null)
            _navigationService.NavigateTo<ProjectFormViewModel>(Project.Id);
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Project is null)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await _projectsApiClient.DeleteProjectAsync(Project.Id);
            _navigationService.NavigateTo<ProjectsListViewModel>();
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
    private async Task SendInviteAsync()
    {
        if (Project is null)
            return;

        if (string.IsNullOrWhiteSpace(InviteEmail))
        {
            InviteMessage = "Ingresá un email válido.";
            return;
        }

        IsInviting = true;
        InviteMessage = null;

        try
        {
            await _invitationsApiClient.CreateInvitationAsync(new CreateInvitationRequest(Project.Id, InviteEmail));
            InviteMessage = "Invitación enviada.";
            InviteEmail = string.Empty;
        }
        catch (ApiException ex)
        {
            InviteMessage = ex.Message;
        }
        catch (Exception)
        {
            InviteMessage = "No se pudo conectar con el servidor.";
        }
        finally
        {
            IsInviting = false;
        }
    }

    [RelayCommand]
    private void CreateTask()
    {
        if (Project is not null)
            _navigationService.NavigateTo<TaskFormViewModel>(new TaskFormNavigationParameter(Project.Id, null));
    }

    [RelayCommand]
    private void OpenTask(TaskListItem task)
    {
        if (Project is not null)
            _navigationService.NavigateTo<TaskFormViewModel>(new TaskFormNavigationParameter(Project.Id, task.Id));
    }
}
