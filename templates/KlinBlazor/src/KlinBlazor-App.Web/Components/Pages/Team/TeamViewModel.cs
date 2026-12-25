using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Data;

using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Components.Pages.Team;

public sealed class TeamViewModel(ITeamService team) : ViewModelBase
{
    public bool IsLoading { get; private set; } = true;

    public IReadOnlyList<TeamMember> Members { get; private set; } = [];

    /// <summary>
    /// Gets the person being added, or null while the dialog is closed.
    /// </summary>
    public TeamMemberForm? Form { get; private set; }

    public async Task LoadAsync()
    {
        Members = await team.GetAllAsync();
        IsLoading = false;
    }

    public void StartAdding()
    {
        ResetResponse();
        Form = new TeamMemberForm();
    }

    public void StopAdding()
    {
        ResetResponse();
        Form = null;
    }

    public async Task<bool> AddAsync()
    {
        TeamMember member = new() { Name = Form!.Name.Trim(), Email = Form.Email.Trim(), Role = Form.Role };
        if (!await CompleteAsync(team.AddAsync(member)))
        {
            return false;
        }

        Form = null;
        return true;
    }

    public Task<bool> UpdateAsync(TeamMember member)
    {
        return CompleteAsync(team.UpdateAsync(member));
    }

    public Task<bool> RemoveAsync(TeamMember member)
    {
        ArgumentNullException.ThrowIfNull(member);
        return CompleteAsync(team.RemoveAsync(member.Id));
    }

    private async Task<bool> CompleteAsync(Task<Result<TeamMember, Failure>> change)
    {
        ResetResponse();
        Result<TeamMember, Failure> result = await change;
        if (result.HasError)
        {
            UpdateResponse(result.FailureValue);
        }

        await LoadAsync();
        return !result.HasError;
    }
}