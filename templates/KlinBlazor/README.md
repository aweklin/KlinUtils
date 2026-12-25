# KlinBlazor-App

A Blazor admin app built with [KlinUtils.Blazor](https://github.com/aweklin/KlinUtils/blob/main/src/KlinUtils.Blazor/README.md) on .NET 11.

## Run it

```bash
dotnet run --project src/KlinBlazor-App.Web
```

Sign in with one of the demo accounts shown on the sign-in page. They come from `appsettings.Development.json` and only work in Development.

```bash
dotnet test
```

## Make it yours

| To change | Edit |
| --- | --- |
| The app's name and company | `Common/AppInfo.cs` |
| Colours, for light and dark | `wwwroot/css/theme.css` |
| The logo and tab icon | `Components/Layout/BrandLogo.razor`, `wwwroot/favicon.svg` |
| The menu | `Components/Layout/NavMenu.razor` |
<!--#if (IncludeSamples) -->
| The currency and date style | `Common/Format.cs` |
| Where data comes from | Implement the interfaces in `Data`, then register them in `DependencyManager.cs` |
<!--#endif -->
| How people sign in | Implement `IUserDirectory`, then register it in `DependencyManager.cs` |

These paths are inside `src/KlinBlazor-App.Web`.

## Before you deploy

- **Set up sign-in.** Outside Development, nobody can sign in until you register your own `IUserDirectory`.
<!--#if (IncludeSamples) -->
- **Replace the sample data.** It is kept in memory, so changes are lost when the app restarts.
<!--#endif -->

## How it is organised

Give each page a folder in `Components/Pages` with the page, its code-behind and a view model based on `ViewModelBase`. The view model holds the state and calls the services, so it can be tested without a browser. Services return a `Result`, which is either the value or the reason it failed.

Pages need a signed-in user unless they say `[AllowAnonymous]`.
