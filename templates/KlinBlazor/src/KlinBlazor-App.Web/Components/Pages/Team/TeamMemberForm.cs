using System.ComponentModel.DataAnnotations;

using KlinBlazor_App.Web.Common;

namespace KlinBlazor_App.Web.Components.Pages.Team;

public sealed class TeamMemberForm
{
    [Required(ErrorMessage = "Enter their name.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter their email address.")]
    [EmailAddress(ErrorMessage = "Enter a full email address, such as name@example.com.")]
    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = Roles.Member;
}