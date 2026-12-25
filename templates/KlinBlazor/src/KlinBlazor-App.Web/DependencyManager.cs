using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Components;
using KlinBlazor_App.Web.Components.Pages.Auth;
#if IncludeSamples
using KlinBlazor_App.Web.Components.Pages.Customers;
using KlinBlazor_App.Web.Components.Pages.Dashboard;
using KlinBlazor_App.Web.Components.Pages.Orders;
using KlinBlazor_App.Web.Components.Pages.Team;
using KlinBlazor_App.Web.Data;
using KlinBlazor_App.Web.Data.Sample;
#endif

using KlinUtils.Blazor.Extensions;

using Microsoft.AspNetCore.Authentication.Cookies;

using Serilog;

namespace KlinBlazor_App.Web;

internal static class DependencyManager
{
    public static void ConfigureAndRun(this WebApplicationBuilder builder)
    {
        AddServices(builder);

        WebApplication app = builder.Build();

        ConfigureMiddleware(app);

        app.Run();
    }

    private static void AddServices(WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, logger) => logger.ReadFrom.Configuration(context.Configuration));

        builder.Services
            .AddRazorComponents()
            .AddInteractiveServerComponents();

        AddAuthentication(builder);

        // KlinUtils.Blazor
        builder.Services.AddToastService();
        builder.Services.AddNavigationProvider();
        builder.Services.AddStorageProvider();
        builder.Services.AddScoped<BrowserScripts>();
#if IncludeSamples

        // Sample data, kept in memory. Replace each registration with your own implementation.
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<ICustomerService, InMemoryCustomerService>();
        builder.Services.AddSingleton<IOrderService, InMemoryOrderService>();
        builder.Services.AddSingleton<ITeamService, InMemoryTeamService>();

        // View models
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<CustomersViewModel>();
        builder.Services.AddTransient<CustomerEditorViewModel>();
        builder.Services.AddTransient<CustomerDetailsViewModel>();
        builder.Services.AddTransient<OrdersViewModel>();
        builder.Services.AddTransient<NewOrderViewModel>();
        builder.Services.AddTransient<TeamViewModel>();
#endif
    }

    private static void AddAuthentication(WebApplicationBuilder builder)
    {
        builder.Services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/auth/login";
                options.AccessDeniedPath = "/auth/access-denied";
                options.ReturnUrlParameter = "returnUrl";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });
#if IncludeSamples
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(Policies.ManageTeam, policy => policy.RequireRole(Roles.Administrator));
#else
        builder.Services.AddAuthorization();
#endif
        builder.Services.AddCascadingAuthenticationState();

        // The demo accounts come from appsettings.Development.json and never work outside Development.
        // Replace this with your identity provider, or ASP.NET Core Identity, before you deploy.
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddSingleton<IUserDirectory, DemoUserDirectory>();
        }
        else
        {
            builder.Services.AddSingleton<IUserDirectory, ClosedUserDirectory>();
        }
    }

    private static void ConfigureMiddleware(WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapSignOut();
        app.MapRazorComponents<Components.App>()
            .AddInteractiveServerRenderMode();
    }
}