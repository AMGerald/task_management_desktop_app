using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Application.Services;
using TaskManagement.Desktop.Contracts.Projects;
using TaskManagement.Desktop.Contracts.Tasks;

namespace TaskManagement.Desktop.ViewModels;

public sealed partial class TaskFormViewModel : ObservableObject, INavigationAware
{
    private static readonly Dictionary<string, string> ContentTypesByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = "application/pdf",
        [".doc"] = "application/msword",
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        [".md"] = "text/markdown",
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".gif"] = "image/gif",
        [".webp"] = "image/webp",
        [".xls"] = "application/vnd.ms-excel",
        [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    };

    private readonly ITasksApiClient _tasksApiClient;
    private readonly IProjectsApiClient _projectsApiClient;
    private readonly IAttachmentsApiClient _attachmentsApiClient;
    private readonly SessionManager _sessionManager;
    private readonly INavigationService _navigationService;

    private int _projectId;
    private int? _taskId;
    private int? _loadedUserAssignedId;
    private TaskItemStatus _originalStatus;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private DateTime? _startDate = DateTime.Today;

    [ObservableProperty]
    private DateTime? _endDate = DateTime.Today.AddDays(7);

    [ObservableProperty]
    private TaskItemStatus _selectedStatus;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private ProjectMemberItem? _selectedAssignee;

    public ObservableCollection<ProjectMemberItem> Members { get; } = [];

    public ObservableCollection<TaskAttachmentItem> Attachments { get; } = [];

    public bool IsEditMode => _taskId is not null;

    public string HeaderText => IsEditMode ? "Editar tarea" : "Nueva tarea";

    public IReadOnlyList<TaskItemStatus> StatusOptions { get; } = Enum.GetValues<TaskItemStatus>();

    public TaskFormViewModel(
        ITasksApiClient tasksApiClient,
        IProjectsApiClient projectsApiClient,
        IAttachmentsApiClient attachmentsApiClient,
        SessionManager sessionManager,
        INavigationService navigationService)
    {
        _tasksApiClient = tasksApiClient;
        _projectsApiClient = projectsApiClient;
        _attachmentsApiClient = attachmentsApiClient;
        _sessionManager = sessionManager;
        _navigationService = navigationService;
    }

    public void OnNavigatedTo(object parameter)
    {
        var navigationParameter = (TaskFormNavigationParameter)parameter;
        _projectId = navigationParameter.ProjectId;
        _taskId = navigationParameter.TaskId;

        OnPropertyChanged(nameof(IsEditMode));
        OnPropertyChanged(nameof(HeaderText));

        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            if (_taskId.HasValue)
            {
                var task = await _tasksApiClient.GetTaskByIdAsync(_taskId.Value);
                Name = task.Name;
                Description = task.Description;
                StartDate = task.StartDate;
                EndDate = task.EndDate;
                SelectedStatus = task.Status;
                _originalStatus = task.Status;
                _loadedUserAssignedId = task.UserAssignedId;

                Attachments.Clear();
                foreach (var attachment in task.Attachments)
                    Attachments.Add(attachment);
            }

            var members = await _projectsApiClient.GetProjectMembersAsync(_projectId);
            Members.Clear();
            foreach (var member in members)
                Members.Add(member);

            var targetAssigneeId = _loadedUserAssignedId ?? _sessionManager.CurrentSession!.UserId;
            SelectedAssignee = Members.FirstOrDefault(m => m.Id == targetAssigneeId);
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
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Description))
        {
            ErrorMessage = "El nombre y la descripción son obligatorios.";
            return;
        }

        if (StartDate is not null && EndDate is not null && EndDate <= StartDate)
        {
            ErrorMessage = "La fecha de fin debe ser posterior a la fecha de inicio.";
            return;
        }

        if (SelectedAssignee is null)
        {
            ErrorMessage = "Seleccioná a quién asignar la tarea.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            if (IsEditMode)
            {
                await _tasksApiClient.UpdateTaskAsync(_taskId!.Value, new UpdateTaskRequest(Name, Description, StartDate, EndDate, SelectedAssignee.Id));

                if (SelectedStatus != _originalStatus)
                    await _tasksApiClient.UpdateTaskStatusAsync(_taskId.Value, new UpdateTaskStatusRequest(SelectedStatus));
            }
            else
            {
                await _tasksApiClient.CreateTaskAsync(new CreateTaskRequest(
                    _projectId, Name, Description, StartDate, EndDate!.Value, SelectedAssignee.Id));
            }

            _navigationService.NavigateTo<ProjectDetailViewModel>(_projectId);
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
        _navigationService.NavigateTo<ProjectDetailViewModel>(_projectId);
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (_taskId is null)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await _tasksApiClient.DeleteTaskAsync(_taskId.Value);
            _navigationService.NavigateTo<ProjectDetailViewModel>(_projectId);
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
    private async Task UploadAttachmentAsync(string filePath)
    {
        if (_taskId is null)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var fileName = Path.GetFileName(filePath);
            var extension = Path.GetExtension(filePath);
            var contentType = ContentTypesByExtension.TryGetValue(extension, out var mapped) ? mapped : "application/octet-stream";

            using var stream = File.OpenRead(filePath);
            var result = await _attachmentsApiClient.UploadAsync(_taskId.Value, stream, fileName, contentType);

            Attachments.Add(new TaskAttachmentItem(result.Id, result.Path, result.Type, result.OriginalFileName));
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
    private async Task DeleteAttachmentAsync(TaskAttachmentItem attachment)
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await _attachmentsApiClient.DeleteAsync(attachment.Id);
            Attachments.Remove(attachment);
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

    public async Task DownloadAttachmentAsync(TaskAttachmentItem attachment, string destinationPath)
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var file = await _attachmentsApiClient.DownloadAsync(attachment.Id);
            await File.WriteAllBytesAsync(destinationPath, file.Content);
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
}
