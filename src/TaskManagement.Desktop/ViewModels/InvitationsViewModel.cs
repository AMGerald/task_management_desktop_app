using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Projects;

namespace TaskManagement.Desktop.ViewModels;

public sealed partial class InvitationsViewModel : ObservableObject
{
    private readonly IInvitationsApiClient _invitationsApiClient;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    public ObservableCollection<InvitationReceivedItem> Invitations { get; } = [];

    public bool HasNoInvitations => !IsBusy && ErrorMessage is null && Invitations.Count == 0;

    public InvitationsViewModel(IInvitationsApiClient invitationsApiClient)
    {
        _invitationsApiClient = invitationsApiClient;

        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var result = await _invitationsApiClient.GetInvitationsReceivedAsync();

            Invitations.Clear();
            foreach (var invitation in result.Items)
                Invitations.Add(invitation);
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
            OnPropertyChanged(nameof(HasNoInvitations));
        }
    }

    [RelayCommand]
    private Task Accept(InvitationReceivedItem invitation) => RespondAsync(invitation, response: true);

    [RelayCommand]
    private Task Reject(InvitationReceivedItem invitation) => RespondAsync(invitation, response: false);

    private async Task RespondAsync(InvitationReceivedItem invitation, bool response)
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await _invitationsApiClient.RespondInvitationAsync(new RespondInvitationRequest(invitation.Id, response));
            await LoadAsync();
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
