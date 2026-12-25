using System.ComponentModel.DataAnnotations;

namespace KlinBlazor_App.Web.Components.Pages.Auth;

public sealed class LoginRequest
{
    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a full email address, such as you@example.com.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter your password.")]
    public string Password { get; set; } = string.Empty;
}