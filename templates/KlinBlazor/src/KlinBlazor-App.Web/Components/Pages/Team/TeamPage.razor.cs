using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Data;

using KlinUtils.Blazor.Components.Views;
using KlinUtils.Blazor.Services.Toasts;

using Microsoft.AspNetCore.Components;

namespace KlinBlazor_App.Web.Components.Pages.Team;

public sealed partial class TeamPage : ComponentBase
{
    private readonly SelectItem[] _roles = [new(Roles.Member, Roles.Member), new(Roles.Administrator, Roles.Administrator)];
    private ConfirmDialogComponent? _confirm;

    [Inject]
    private TeamViewModel ViewModel { get; set; } = null!;

    [Inject]
    private IToastService Toasts { get; set; } = null!;

    protected override Task OnInitializedAsync()
    {
        return ViewModel.LoadAsync();
    }

    private async Task AddAsync()
    {
        string name = ViewModel.Form!.Name.Trim();
        if (await ViewModel.AddAsync())
        {
            Toasts.ShowSuccess($"{name} is on the team.");
        }
    }

    private async Task ChangeRoleAsync(TeamMember member)
    {
        string role = member.Role == Roles.Member ? Roles.Administrator : Roles.Member;
        if (await ViewModel.UpdateAsync(member with { Role = role }))
        {
            Toasts.ShowSuccess($"{member.Name} is now {(role == Roles.Member ? "a member" : "an administrator")}.");
        }
    }

    private async Task RemoveAsync(TeamMember member)
    {
        if (await _confirm!.ShowAsync($"{member.Name} will no longer be able to sign in.") && await ViewModel.RemoveAsync(member))
        {
            Toasts.ShowSuccess($"{member.Name} was removed.");
        }
    }
}