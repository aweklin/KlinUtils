using System.Security.Claims;

using KlinBlazor_App.Web.Common;

using KlinUtils.Common.Monads.Results;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;

namespace KlinBlazor_App.Web.Components.Pages.Auth;

public sealed partial class LoginPage : ComponentBase
{
    [Inject]
    private IUserDirectory UserDirectory { get; set; } = null!;

    [Inject]
    private NavigationManager Navigation { get; set; } = null!;

    [CascadingParameter]
    private HttpContext? HttpContext { get; set; }

    [SupplyParameterFromForm(FormName = "login")]
    private LoginRequest? Request { get; set; }

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    private string? ErrorMessage { get; set; }

    private IReadOnlyList<DemoUser> DemoUsers => UserDirectory is DemoUserDirectory demo ? demo.Users : [];

    protected override void OnInitialized()
    {
        Request ??= new LoginRequest();
    }

    private async Task SignInAsync()
    {
        Result<ClaimsIdentity, Failure> result = await UserDirectory.SignInAsync(Request!.Email, Request.Password);
        if (result.HasError)
        {
            ErrorMessage = result.FailureValue.FirstErrorAsString;
            return;
        }

        await HttpContext!.SignInAsync(new ClaimsPrincipal(result.SuccessValue));
        Navigation.NavigateTo(LocalUrl.OrHome(ReturnUrl));
    }
}