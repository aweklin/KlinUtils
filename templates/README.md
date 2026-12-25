# KlinBlazor

A `dotnet new` template for admin apps in the Aweklin style, built with [KlinUtils.Blazor](https://www.nuget.org/packages/KlinUtils.Blazor). It needs the .NET 11 SDK.

## Install

```bash
dotnet new install KlinBlazor.Templates
```

## Create an app

```bash
dotnet new klinblazor -n Contoso.Sales
cd Contoso.Sales
dotnet run --project src/Contoso.Sales.Web
```

Sign in with one of the demo accounts shown on the sign-in page. Visual Studio and Rider also list the template, as **KlinBlazor Admin App**, when you create a project.

| Option | Default | Meaning |
| --- | --- | --- |
| `--include-showcase` | `true` | Adds `/components`, a gallery with a live example and the code of every KlinUtils.Blazor component. |
| `--no-restore` | `false` | Skips `dotnet restore`. |

## What you get

- Sign-in with cookies, two roles, and pages that need a signed-in user by default
- A dashboard with charts, plus customers, orders, team, settings and help pages
- Light and dark themes, with every colour in one file
- View models, services and sample data that you replace with your own
- Unit tests, and integration tests that check who can open what

## Update or remove

```bash
dotnet new update
dotnet new uninstall KlinBlazor.Templates
```

## Work on the template

`KlinBlazor` is an ordinary solution, so open `KlinBlazor/KlinBlazor-App.slnx` and run it. `KlinBlazor-App` and `KlinBlazor_App` are replaced by the new project's name.

Then check that new projects build and pass their tests, with and without the gallery:

```bash
./templates/verify.sh
```

The script packs the template and installs it into a temporary folder, so it does not touch the templates you have installed.
