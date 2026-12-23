# KlinUtils.Blazor 🧩

A lightweight, flexible Blazor component library built with clean markup, extensibility, and developer ergonomics in mind.

[![NuGet](https://img.shields.io/nuget/v/KlinUtils.Blazor.svg)](https://www.nuget.org/packages/KlinUtils.Blazor)
[![NuGet Downloads](https://img.shields.io/nuget/dt/KlinUtils.Blazor.svg)](https://www.nuget.org/packages/KlinUtils.Blazor)
[![GitHub Stars](https://img.shields.io/github/stars/aweklin/KlinUtils?style=social)](https://github.com/aweklin/KlinUtils)

- [Getting started](#-getting-started): [install](#install), [styles](#styles), [render modes](#render-modes), [things the components share](#things-the-components-share)
- [Form inputs](#-form-inputs): [text](#textfieldcomponent), [number](#numbertextfieldcomponentt), [text area](#textareacomponent), [password](#passwordfieldcomponent), [search](#searchfieldcomponent), [select](#selectcomponentt), [autocomplete](#autocompletecomponentt), [multi-select](#multiselectcomponentt), [checkbox](#checkboxcomponent), [switch](#switchcomponent), [radio group](#radiogroupcomponentt), [slider](#slidercomponent), [rating](#ratingcomponent), [date](#dateonlycomponent), [time](#timeonlycomponent), [date range](#daterangecomponent), [file](#filecomponent), [file drop](#filedropcomponent), [form field](#formfieldcomponent), [validation](#validation)
- [Buttons and menus](#-buttons-and-menus): [button](#buttoncomponent), [copy button](#copybuttoncomponent), [dropdown menu](#dropdownmenucomponent)
- [Feedback](#-feedback): [toast](#toastcontainercomponent-and-itoastservice), [alert](#alertcomponent), [progress bar](#progressbarcomponent), [spinner](#spinnercomponent), [skeleton](#skeletoncomponent), [empty state](#emptystatecomponent)
- [Overlays](#-overlays): [modal dialog](#modaldialogcomponent), [confirm dialog](#confirmdialogcomponent), [drawer](#drawercomponent), [popover](#popovercomponent), [tooltip](#tooltipcomponent), [focus trap](#focustrapcomponent)
- [Navigation](#-navigation): [tabs](#tabscomponent), [accordion](#accordioncomponent), [breadcrumb](#breadcrumbcomponent), [pagination](#paginationcomponent), [stepper](#steppercomponent)
- [Data display](#-data-display): [data table](#datatablecomponenttitem), [card](#cardcomponent), [badge](#badgecomponent), [chip](#chipcomponent), [avatar](#avatarcomponent), [timeline](#timelinecomponent), [divider](#dividercomponent)
- [Layout helpers](#-layout-helpers): [fragment](#fragmentcomponent), [container](#containercomponent-and-containerstatescomponent)
- [Services](#-services): [navigation provider](#inavigationprovider), [storage provider](#istorageprovider)
- [Testing](#-testing) and [contributing](#-contributing)

---

# 🚀 Getting started

## Install

KlinUtils.Blazor needs .NET 11.

```bash
dotnet add package KlinUtils.Blazor
```

Add the namespaces to your app's `_Imports.razor`:

```text
@using KlinUtils.Blazor.Components.Views
@using KlinUtils.Blazor.Components.Views.ContainerComponents
@using KlinUtils.Blazor.Services.Toasts
@using KlinUtils.Common.Enums
```

Register the services you use in `Program.cs`:

```csharp
using KlinUtils.Blazor.Extensions;

builder.Services.AddToastService();        // IToastService
builder.Services.AddNavigationProvider();  // INavigationProvider
builder.Services.AddStorageProvider();     // IStorageProvider
```

## Styles

The components use [Tailwind CSS](https://tailwindcss.com) v4 class names. The package includes a stylesheet with exactly the classes the components need, so your app does not have to use Tailwind itself. Link it in the `<head>` of `App.razor`, or `wwwroot/index.html` in a standalone WebAssembly app:

```html
<link rel="stylesheet" href="_content/KlinUtils.Blazor/klinutils.css" />
<link rel="stylesheet" href="app.css" />
```

- **Keep it before your own stylesheet**, so that your styles win.
- **If you use Tailwind v4 yourself**, link it in the same way. Tailwind cannot find class names inside a compiled package, so your own build does not include the library's classes.
- **It includes Tailwind's reset**, inside a cascade layer. Any rule outside a layer, such as Bootstrap's or your own, overrides it.
- **Classes you pass in yourself** (for example `CssClass="mt-8"`) only work if your app defines them. The bundled stylesheet contains only the library's defaults.

## Render modes

Components that respond to clicks or typing need an interactive render mode (`InteractiveServer`, `InteractiveWebAssembly` or `InteractiveAuto`). These also work on static server-rendered pages: alert, avatar, badge, breadcrumb, card, chip without a remove button, divider, empty state, form field, progress bar, skeleton, spinner, stepper, timeline and tooltip.

## Things the components share

| Member | Meaning |
| --- | --- |
| `CssClass` | Styles the component. In components with a full default look, such as inputs, buttons and cards, your value **replaces** the default classes. Where the default is empty, such as the drawer or avatar, your classes are **added**. |
| `IsDisabled` | Disables the control. |
| `IsRequired` | Adds the HTML `required` attribute to an input. |
| `Enable()`, `Disable()` | Change `IsDisabled` from code through an `@ref`. |
| `SetValue(value)` | Changes an input's value from code and raises `ValueChanged`. |
| Extra attributes | Components marked **accepts extra attributes** pass attributes such as `id`, `name`, `data-*` or `aria-label` to their main element. On other components, an unknown attribute is an error. |

`AlertType` (`None`, `Info`, `Warning`, `Error`, `Success`) picks the colour in alerts, toasts, badges, progress bars and timelines. `ComponentSize` is `Small`, `Medium` or `Large`.

Every word a component shows, including labels for screen readers, has a parameter, so you can translate it.

---

# 📝 Form inputs

Every input supports `@bind-Value`, except where the table says otherwise.

### `TextFieldComponent`

A single-line text input. The value updates on every keystroke.

```razor
<TextFieldComponent Type="email" Placeholder="you@example.com" MaxLength="100" @bind-Value="_email" />

@code {
    private string _email = string.Empty;
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Value` | `string` | `""` | The text. |
| `Type` | `string` | `"text"` | The HTML input type, such as `email`, `tel` or `number`. |
| `Placeholder` | `string` | `""` | Hint shown while empty. |
| `MinLength`, `MaxLength` | `int` | `0`, no limit | Length limits. |
| `MinValue`, `MaxValue` | `double` | no limit | Limits for `Type="number"`. |

### `NumberTextFieldComponent<T>`

A text input that parses numbers in the user's culture. In German, `1,5` is one and a half.

```razor
<NumberTextFieldComponent T="decimal" Placeholder="Price" @bind-Value="_price" />
<NumberTextFieldComponent T="int?" Placeholder="Optional quantity" @bind-Value="_quantity" />

@code {
    private decimal _price;
    private int? _quantity;
}
```

`T` is any number type. Clearing the field gives `0`, or `null` for a nullable type. Text that is not a number leaves the value unchanged. It also has `Placeholder`.

### `TextAreaComponent`

A multi-line text input.

```razor
<TextAreaComponent Rows="5" Placeholder="Tell us more" @bind-Value="_notes" />

@code {
    private string _notes = string.Empty;
}
```

`Rows` sets the height (default `3`). It also has `Placeholder`. `Type` has no effect.

### `PasswordFieldComponent`

A password input with a button that shows what was typed. Accepts extra attributes.

```razor
<PasswordFieldComponent AutoComplete="new-password" Placeholder="Choose a password" @bind-Value="_password" />

@code {
    private string _password = string.Empty;
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Placeholder` | `string` | `""` | Hint shown while empty. |
| `AutoComplete` | `string` | `"current-password"` | Hint for password managers. Use `new-password` when choosing one. |
| `ShowText`, `HideText` | `string` | `"Show"`, `"Hide"` | Text on the button. |
| `RevealLabel` | `string` | `"Show password"` | The button's name for screen readers. |

### `SearchFieldComponent`

A search box that updates its value only after the user pauses, so you can search without a request per keystroke. Enter updates it at once. Accepts extra attributes.

```razor
<SearchFieldComponent Placeholder="Search customers" Value="@_term" ValueChanged="SearchAsync" />

@code {
    private string _term = string.Empty;

    private async Task SearchAsync(string term)
    {
        _term = term;
        await Task.CompletedTask; // Load the results here.
    }
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Placeholder` | `string` | `"Search"` | Hint, and the name for screen readers. |
| `DebounceMilliseconds` | `int` | `300` | How long to wait after the last keystroke. |
| `ClearLabel` | `string` | `"Clear search"` | Name of the clear button. |

### `SelectComponent<T>`

A native drop-down list. `T` can be a string, number, `bool`, enum or another type that Blazor can bind.

```razor
<SelectComponent T="int" Items="_cities" Placeholder="Choose a city" @bind-Value="_cityId" />

@code {
    private int _cityId;
    private readonly SelectItem[] _cities = [new("1", "Lagos"), new("2", "Abuja")];
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<SelectItem>` | empty | The options. `SelectItem(Value, Text)` holds the value as text. |
| `Placeholder` | `string` | `""` | Text of an extra first option. |
| `InitialValue` | `string` | `""` | Value of the placeholder option. By default, it is `0` for `int` and `double`, and empty for other types. |

`ValueChanged` fires when the user picks an option or you call `SetValue`, not when the parent changes `Value`.

### `AutocompleteComponent<T>`

A text box that suggests options as the user types. Only an option from the list can be chosen. Leaving the field restores the last choice, and deleting the text clears the value. Accepts extra attributes.

```razor
<AutocompleteComponent T="int" Items="_cities" Placeholder="Type a city" @bind-Value="_cityId" />

@code {
    private int _cityId;
    private readonly SelectItem[] _cities = [new("1", "Lagos"), new("2", "Abuja"), new("3", "Lafia")];
}
```

To look options up on a server, set `SearchProvider` instead of `Items`:

```razor
<AutocompleteComponent T="int" SearchProvider="FindCustomersAsync" SelectedText="Ada Lovelace" @bind-Value="_customerId" />

@code {
    private int _customerId = 7;

    private async Task<IEnumerable<SelectItem>> FindCustomersAsync(string text, CancellationToken cancellationToken)
    {
        await Task.Delay(100, cancellationToken); // Call your API here, passing the token on.
        return [new("7", "Ada Lovelace"), new("8", "Alan Turing")];
    }
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<SelectItem>` | empty | Options to filter in memory. |
| `SearchProvider` | `Func<string, CancellationToken, Task<IEnumerable<SelectItem>>>?` | none | Looks up options. The token is cancelled when the user types again. |
| `SelectedText` | `string?` | none | Text for a value that is already set when you use `SearchProvider`. |
| `DebounceMilliseconds` | `int` | `300` | Pause before `SearchProvider` is called. |
| `MaxResults` | `int` | `50` | Most suggestions to show. |
| `Placeholder` | `string` | `""` | Hint shown while empty. |
| `SearchingText`, `NoMatchesText` | `string` | `"Searching..."`, `"No matches"` | Messages in the list. |

Keys: Up and Down move through the list, Enter chooses and Escape closes.

### `MultiSelectComponent<T>`

A drop-down list where several options can be ticked. Accepts extra attributes.

```razor
<MultiSelectComponent T="string" Items="_skills" IsFilterable="true" Placeholder="Choose skills" @bind-Value="_chosen" />

@code {
    private IReadOnlyList<string> _chosen = ["cs"];
    private readonly SelectItem[] _skills = [new("cs", "C#"), new("js", "JavaScript"), new("sql", "SQL")];
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Value` | `IReadOnlyList<T>` | none | The chosen values. Each change passes a new list. |
| `Items` | `IEnumerable<SelectItem>` | empty | The options. |
| `Placeholder` | `string` | `"Select options"` | Text while nothing is chosen. |
| `MaxNames` | `int` | `3` | How many names the closed box lists before it shows a count. |
| `CountText` | `string` | `"{0} selected"` | The count's text. |
| `IsFilterable` | `bool` | `false` | Adds a filter box. |
| `FilterPlaceholder` | `string` | `"Filter options"` | The filter box's hint. |

### `CheckboxComponent`

Binds with `@bind-IsChecked`.

```razor
<CheckboxComponent Label="I accept the terms" @bind-IsChecked="_accepted" />

@code {
    private bool _accepted;
}
```

Parameters: `Label`, `IsChecked` and `IsDisabled`. From code, use `SetChecked(bool)` and `ToggleCheckChanged()`. It cannot be operated with the keyboard yet, so prefer the switch where that matters.

### `SwitchComponent`

Turns a setting on or off. Accepts extra attributes.

```razor
<SwitchComponent Label="Email notifications" @bind-Value="_isOn" />

@code {
    private bool _isOn = true;
}
```

Without a `Label`, pass an `aria-label`.

### `RadioGroupComponent<T>`

Picks one option from a short list. Accepts extra attributes.

```razor
<RadioGroupComponent T="AlertType" Legend="Severity" IsInline="true" Items="_types" @bind-Value="_type" />

@code {
    private AlertType _type = AlertType.Info;
    private readonly SelectItem[] _types = [new("Info", "Information"), new("Error", "Error")];
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<SelectItem>` | empty | The options. |
| `Legend` | `string?` | none | The question above the options. |
| `IsInline` | `bool` | `false` | Puts the options in a row. |

### `SliderComponent`

Picks a `double` from a range by dragging. Accepts extra attributes.

```razor
<SliderComponent Min="0" Max="1" Step="0.05" ShowValue="true" ValueFormat="P0" aria-label="Discount" @bind-Value="_discount" />

@code {
    private double _discount = 0.1;
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Min`, `Max`, `Step` | `double` | `0`, `100`, `1` | The range and its steps. |
| `ShowValue` | `bool` | `false` | Shows the number beside the slider. |
| `ValueFormat` | `string?` | none | A .NET format string for that number. |

### `RatingComponent`

Collects or shows a star rating as an `int`. Accepts extra attributes.

```razor
<RatingComponent Label="Rate your order" @bind-Value="_stars" />
<RatingComponent Value="4" IsReadOnly="true" />

@code {
    private int _stars;
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Max` | `int` | `5` | Number of stars. |
| `IsReadOnly` | `bool` | `false` | Shows the rating without letting the user change it. |
| `Label` | `string` | `"Rating"` | Name for screen readers. |
| `ValueText` | `string` | `"{0} out of {1}"` | How a rating is read out. |

### `DateOnlyComponent`

The browser's date picker, bound to a `DateOnly`.

```razor
<DateOnlyComponent @bind-Value="_birthday" />

@code {
    private DateOnly _birthday;
}
```

The value cannot be null: an empty field is `default(DateOnly)`. It also has `Placeholder`, which most browsers ignore for dates.

### `TimeOnlyComponent`

The browser's time picker, bound to a `TimeOnly?`. An empty field is `null`. Accepts extra attributes.

```razor
<TimeOnlyComponent Min="new TimeOnly(9, 0)" Max="new TimeOnly(17, 0)" StepSeconds="900" @bind-Value="_start" />

@code {
    private TimeOnly? _start = new TimeOnly(9, 30);
}
```

`Min` and `Max` are checked by the browser when a form is submitted, so validate them in your own code too. `StepSeconds` is the interval (default `60`). Below 60, the field also shows seconds.

### `DateRangeComponent`

A start and an end date. Moving one past the other moves both, so the range is never the wrong way round.

```razor
<DateRangeComponent Legend="Stay" StartLabel="Check in" EndLabel="Check out" @bind-StartDate="_from" @bind-EndDate="_to" />

@code {
    private DateOnly? _from;
    private DateOnly? _to;
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `StartDate`, `EndDate` | `DateOnly?` | none | The range. Bind each with `@bind-`. |
| `Min`, `Max` | `DateOnly?` | none | The earliest and latest dates offered. |
| `Legend` | `string?` | none | A heading for both fields. |
| `StartLabel`, `EndLabel` | `string` | `"From"`, `"To"` | The fields' labels. |
| `InputCssClass` | `string` | input style | Classes for both inputs. |

### `FileComponent`

A plain file input for one file. Binds with `@bind-SelectedFile`.

```razor
<FileComponent @bind-SelectedFile="_file" />

@code {
    private IBrowserFile _file = null!;
}
```

`SelectedFile` is null until the user chooses a file. `SetSelectedFile(file)` sets it from code. `Type` and `Placeholder` have no effect.

### `FileDropComponent`

An area to drop files on, or click to choose them. It checks type, size and count, and lists the files with remove buttons. Binds with `@bind-Files`.

```razor
<FileDropComponent Accept=".pdf,image/*" MaxFiles="3" MaxFileSize="MaxSize" HelpText="PDF or images, up to 5 MB each" @bind-Files="_files" />
<ButtonComponent Label="Upload" OnClick="Upload" />

@code {
    private const long MaxSize = 5 * 1024 * 1024;
    private IReadOnlyList<IBrowserFile> _files = [];

    private async void Upload()
    {
        foreach (IBrowserFile file in _files)
        {
            // OpenReadStream stops at 500 KB unless you pass a limit.
            await using Stream stream = file.OpenReadStream(MaxSize);
        }
    }
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Files` | `IReadOnlyList<IBrowserFile>` | empty | The accepted files. Choosing again replaces them. |
| `Accept` | `string?` | any | File extensions or MIME types, separated by commas. |
| `MaxFileSize` | `long` | 10 MB | Largest file, in bytes. |
| `MaxFiles` | `int` | `1` | Most files at once. |
| `Label`, `HelpText` | `string` | `"Drop files here or click to browse"`, none | Text in the area. |
| `ChildContent` | `RenderFragment?` | none | Replaces that text. Keep `Label` meaningful, because screen readers use it. |
| `WrongTypeText`, `TooLargeText`, `TooManyText` | `string` | English messages | Errors. `{0}` and `{1}` are filled in with the file name and limit, or just the limit for `TooManyText`. |
| `RemoveLabel` | `string` | `"Remove"` | Name of the remove buttons. |

These checks run in the browser's session and use what the browser reports. Check uploads on your server too.

### `FormFieldComponent`

Adds a label, help text and an error to any input.

```razor
<FormFieldComponent Label="Email" IsRequired="true" HelpText="We never share it" Error="@_error">
    <TextFieldComponent Type="email" IsRequired="true" @bind-Value="_email" />
</FormFieldComponent>

@code {
    private string _email = string.Empty;
    private string? _error;
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Label` | `string` | `""` | The label. |
| `For` | `string?` | none | The input's `id`. Leave it out for a single input placed inside. Set it for the autocomplete and multi-select, and give them the same `id`. |
| `HelpText`, `Error` | `string?` | none | Text under the input. |
| `IsRequired` | `bool` | `false` | Marks the label with an asterisk. |

### Validation

All inputs work inside an `EditForm`, and every rule is checked when the form is submitted.

```razor
<EditForm Model="_model" OnValidSubmit="Save">
    <DataAnnotationsValidator />
    <FormFieldComponent Label="Password">
        <PasswordFieldComponent AutoComplete="new-password" @bind-Value="_model.Password" />
    </FormFieldComponent>
    <ValidationMessage For="() => _model.Password" />
    <ButtonComponent Type="submit" Label="Save" />
</EditForm>

@code {
    private readonly SignUp _model = new();

    private void Save()
    {
    }

    private sealed class SignUp
    {
        [Required, MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }
}
```

The password, search, autocomplete, multi-select, switch, radio group, slider, rating and time inputs also validate as soon as the user changes them, and set `aria-invalid` on an error. The text, number, text area, select, checkbox, date, date range and file inputs do not notify the form of each change, so their messages only update on submit.

To build your own input with the same behaviour, inherit from `InputComponentBase<T>` and call `SetValue`.

---

# 🔘 Buttons and menus

### `ButtonComponent`

```razor
<ButtonComponent Label="Save" OnClick="Save" />
<ButtonComponent Label="Profile" UseImage="true" ImageUrl="_icon" ImageAlt="" OnClick="Save" />
<ButtonComponent Type="submit" CssClass="rounded bg-green-700 px-4 py-2 text-white">
    <Content><strong>Submit</strong></Content>
</ButtonComponent>

@code {
    private readonly Uri _icon = new("images/user.svg", UriKind.Relative);

    private void Save()
    {
    }
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Label` | `string?` | `"Button"` | The text. |
| `Type` | `string` | `"button"` | `button`, `submit` or `reset`. |
| `OnClick` | `Action` | none | Called on click. It is an `Action`, so an async handler must be `async void`; use a plain `<button>` if you need the task awaited. |
| `Content` | `RenderFragment?` | none | Replaces the label and image. |
| `UseImage`, `ImageUrl`, `ImageAlt`, `ImageCssClass` | `bool`, `Uri?`, `string?`, `string` | off | An image before the label. |

From code: `Click()`, `SetLabel(text)`, `Enable()` and `Disable()`.

### `CopyButtonComponent`

Copies text to the clipboard and confirms it for two seconds. Accepts extra attributes.

```razor
<CopyButtonComponent Text="INV-0007" Label="Copy number" />
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Text` | `string` | `""` | The text to copy. |
| `Label`, `CopiedLabel` | `string` | `"Copy"`, `"Copied"` | The button's text before and after. |
| `OnCopied` | `EventCallback<bool>` | none | Raised afterwards. `false` means the browser refused. |

Browsers only allow copying on HTTPS pages and on localhost.

### `DropdownMenuComponent`

A button that opens a menu of `DropdownMenuItemComponent` actions or links. Accepts extra attributes.

```razor
<DropdownMenuComponent Label="Actions" Placement="OverlayPlacement.BottomEnd">
    <DropdownMenuItemComponent Label="Edit" OnClick="Edit" />
    <DropdownMenuItemComponent Label="View invoice" Href="/invoices/7" />
    <DropdownMenuItemComponent Label="Archive" IsDisabled="true" />
    <DropdownMenuItemComponent Label="Delete" IsDestructive="true" OnClick="Delete" />
</DropdownMenuComponent>

@code {
    private void Edit()
    {
    }

    private void Delete()
    {
    }
}
```

| Menu parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Label` | `string` | `"Options"` | The button's text, and the menu's name. |
| `TriggerContent` | `RenderFragment?` | none | Replaces the button's text. |
| `Placement` | `OverlayPlacement` | `BottomStart` | `BottomStart`, `BottomEnd`, `TopStart` or `TopEnd`. |
| `MenuCssClass` | `string` | `""` | Classes added to the menu. |

| Item parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Label` | `string` | `""` | The item's text. |
| `ChildContent` | `RenderFragment?` | none | Replaces the text. |
| `OnClick` | `EventCallback` | none | Raised after the menu closes. |
| `Href` | `string?` | none | Makes the item a link. |
| `IsDisabled`, `IsDestructive` | `bool` | `false` | Greys the item out, or shows it in red. |

Keys: the arrow keys, Home and End move between items, and Escape closes the menu. Call `Close()` to close it from code. A parent with `overflow: hidden` or `overflow: auto` cuts the menu off; the same goes for popovers and tooltips.

---

# 💬 Feedback

### `ToastContainerComponent` and `IToastService`

Short notifications in a corner of the screen.

1. Register the service in `Program.cs` with `builder.Services.AddToastService();`.
2. Put **one** container on the page, in an interactive part of your app such as `MainLayout.razor` or `Routes.razor`:

```razor
<ToastContainerComponent Position="ToastPosition.BottomRight" />
```

3. Show toasts from any interactive component:

```razor
@inject IToastService Toasts

<button @onclick="Save">Save</button>

@code {
    private void Save()
    {
        Toasts.ShowSuccess("The customer was saved.", "Done");
        Toasts.Show(AlertType.Warning, "You are offline.", duration: TimeSpan.Zero); // Stays until dismissed.
    }
}
```

| Service member | Meaning |
| --- | --- |
| `ShowInfo`, `ShowSuccess`, `ShowWarning`, `ShowError` `(message, title)` | Show a toast for five seconds. |
| `Show(type, message, title, duration)` | Also sets how long it stays. Zero keeps it until it is dismissed. |
| `Dismiss(id)`, `Clear()` | Remove one toast, using the id that `Show` returned, or all of them. |
| `Toasts`, `Changed` | The current toasts, and an event for when they change. |

| Container parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Position` | `ToastPosition` | `TopRight` | `TopRight`, `TopLeft`, `TopCenter`, `BottomRight`, `BottomLeft` or `BottomCenter`. |
| `MaxVisible` | `int` | `5` | Most toasts on screen. Others wait their turn. |
| `AriaLabel`, `DismissLabel` | `string` | `"Notifications"`, `"Dismiss"` | Names for screen readers. |

The countdown pauses while the user hovers over a toast or focuses it. If toasts never appear, check that the container and the calling component both use an interactive render mode, and the same one. Server and WebAssembly components each have their own `IToastService`.

`ToastComponent` is a single toast. The container renders it for you.

### `AlertComponent`

A message in the page, with an optional list.

```razor
<AlertComponent Type="AlertType.Error" Message="Please fix these problems:" Data="_errors" />

@code {
    private readonly string[] _errors = ["Name is required", "Email is not valid"];
}
```

Parameters: `Type` (`AlertType`), `Message` and `Data` (`IEnumerable<string>`). `AlertType.None` has no colour.

### `ProgressBarComponent`

```razor
<ProgressBarComponent Label="Uploading" Value="_done" Max="20" ShowPercentage="true" />
<ProgressBarComponent Label="Preparing" Type="AlertType.Info" />

@code {
    private double _done = 5;
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Value` | `double?` | none | Progress so far. Without it, the bar pulses. |
| `Max` | `double` | `100` | The value that means finished. |
| `Label` | `string?` | none | Text above the bar. |
| `ShowPercentage` | `bool` | `false` | Shows the percentage too. |
| `Type` | `AlertType` | `Success` | The colour. |

### `SpinnerComponent`

```razor
<SpinnerComponent Size="ComponentSize.Large" Label="Loading orders..." ShowLabel="true" />
```

`Label` (default `"Loading..."`) is always read out, and visible with `ShowLabel`. The spinner takes its colour from the text colour in `CssClass`.

### `SkeletonComponent`

Grey placeholders while content loads.

```razor
<SkeletonComponent Lines="4" />
<SkeletonComponent IsCircle="true" />
```

### `EmptyStateComponent`

```razor
<EmptyStateComponent Title="No orders yet" Description="Orders appear here once customers buy something.">
    <IconContent><span class="text-4xl">📦</span></IconContent>
    <ChildContent><a href="/products">Add a product</a></ChildContent>
</EmptyStateComponent>
```

`Title` defaults to `"Nothing here yet"`. `Description`, `IconContent` and `ChildContent` are optional.

---

# 🪟 Overlays

### `ModalDialogComponent`

A dialog for any content. Open it with `IsVisible`, or with `Show()` and `Hide()`.

```razor
<button @onclick="() => _dialog?.Show()">Open</button>

<ModalDialogComponent @ref="_dialog">
    <ModalContent>
        <h3 id="modal-title" class="text-lg">Welcome</h3>
        <button @onclick="() => _dialog?.Hide()">Close</button>
    </ModalContent>
</ModalDialogComponent>

@code {
    private ModalDialogComponent? _dialog;
}
```

Give your heading the id `modal-title`, because the dialog uses it as its name. It has no close button of its own, does not close with Escape and does not move keyboard focus. Wrap the content in a [focus trap](#focustrapcomponent) to add those.

### `ConfirmDialogComponent`

Asks the user to confirm an action. `ShowAsync` waits for the answer.

```razor
<button @onclick="DeleteAsync">Delete</button>

<ConfirmDialogComponent @ref="_confirm" Title="Delete invoice?" ConfirmLabel="Delete" IsDestructive="true" />

@code {
    private ConfirmDialogComponent? _confirm;

    private async Task DeleteAsync()
    {
        if (_confirm is not null && await _confirm.ShowAsync("Invoice 7 will be removed for good."))
        {
            // Delete it.
        }
    }
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `IsVisible` | `bool` | `false` | Opens the dialog without `ShowAsync`. Use `@bind-IsVisible`. |
| `Title` | `string` | `"Are you sure?"` | The heading. |
| `Message` | `string` | `""` | The text, unless you pass one to `ShowAsync`. |
| `ChildContent` | `RenderFragment?` | none | Replaces the message. |
| `ConfirmLabel`, `CancelLabel` | `string` | `"Confirm"`, `"Cancel"` | The buttons. |
| `IsDestructive` | `bool` | `false` | Makes the confirm button red. |
| `OnConfirm`, `OnCancel` | `EventCallback` | none | Raised with the answer. |

Escape counts as cancel. Clicking outside does nothing, so that an answer is never given by accident.

### `DrawerComponent`

A panel attached to one edge of the screen.

```razor
<button @onclick="() => _isOpen = true">Filters</button>

<DrawerComponent Title="Filters" Side="DrawerSide.Left" @bind-IsOpen="_isOpen">
    <ChildContent>
        <SwitchComponent Label="In stock only" @bind-Value="_inStock" />
    </ChildContent>
    <FooterContent>
        <button @onclick="() => _isOpen = false">Apply</button>
    </FooterContent>
</DrawerComponent>

@code {
    private bool _isOpen;
    private bool _inStock;
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `IsOpen` | `bool` | `false` | Whether it is open. Or call `OpenAsync()` and `CloseAsync()`. |
| `Title` | `string` | `""` | The heading, and the name for screen readers. |
| `Side` | `DrawerSide` | `Right` | `Right`, `Left`, `Top` or `Bottom`. |
| `ChildContent`, `FooterContent` | `RenderFragment?` | none | The body, and a fixed area under it. |
| `CloseOnBackdropClick` | `bool` | `true` | Whether clicking outside closes it. |
| `CloseLabel` | `string` | `"Close"` | Name of the close button. |

### `PopoverComponent`

A button that opens a small panel for any content. Accepts extra attributes.

```razor
<PopoverComponent Label="Delivery details" Placement="OverlayPlacement.BottomStart">
    <p>Orders before noon arrive the next day.</p>
</PopoverComponent>
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Label` | `string` | `"More"` | The button's text, and the panel's name. |
| `TriggerContent` | `RenderFragment?` | none | Replaces the button's text. |
| `ChildContent` | `RenderFragment?` | none | The panel's content. |
| `IsOpen` | `bool` | `false` | Use `@bind-IsOpen`, or `OpenAsync()` and `CloseAsync()`. |
| `Placement` | `OverlayPlacement` | `BottomStart` | Where it opens. |
| `PanelCssClass` | `string` | panel style | Replaces the panel's classes. |

It closes with Escape or a click outside.

### `TooltipComponent`

A short hint on hover or keyboard focus.

```razor
<TooltipComponent Text="Saves without closing" Placement="TooltipPlacement.Right">
    <button>Save</button>
</TooltipComponent>
```

`Placement` is `Top` (default), `Bottom`, `Left` or `Right`. Touch screens have no hover, so do not put essential information in a tooltip.

### `FocusTrapComponent`

Used by the drawer and confirm dialog, and available for your own overlays. While it is on the page, it keeps keyboard focus inside and stops the page behind from scrolling. When it is removed, focus goes back to where it was. Accepts extra attributes.

```razor
@if (_isOpen)
{
    <FocusTrapComponent role="dialog" aria-modal="true" aria-label="Terms" OnEscape="() => _isOpen = false">
        <p>The terms...</p>
        <button @onclick="() => _isOpen = false">Close</button>
    </FocusTrapComponent>
}

@code {
    private bool _isOpen;
}
```

---

# 🧭 Navigation

### `TabsComponent`

```razor
<TabsComponent AriaLabel="Customer" @bind-ActiveKey="_tab">
    <TabComponent Key="details" Title="Details">Name and address</TabComponent>
    <TabComponent Key="orders" Title="Orders">
        <TitleContent>Orders <BadgeComponent Label="3" IsPill="true" /></TitleContent>
        <ChildContent>Three orders</ChildContent>
    </TabComponent>
    <TabComponent Key="history" Title="History" IsDisabled="true" />
</TabsComponent>

@code {
    private string? _tab = "orders";
}
```

| Tabs parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `ActiveKey` | `string?` | first enabled tab | The active tab's key. |
| `AriaLabel` | `string` | `"Tabs"` | Name of the tab list. |
| `PanelCssClass` | `string` | `"py-4"` | Classes for the content. |

| Tab parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Key` | `string?` | the title | Identifies the tab. |
| `Title` | `string` | `""` | The tab's text. |
| `TitleContent` | `RenderFragment?` | none | Replaces the text. |
| `ChildContent` | `RenderFragment?` | none | Shown while the tab is active. |
| `IsDisabled` | `bool` | `false` | Whether the tab can be opened. |

Only the active tab's content exists, so a component inside a tab starts again each time the tab is opened. Keep its state in the parent. Keys: Left, Right, Home and End.

### `AccordionComponent`

```razor
<AccordionComponent AllowMultiple="true">
    <AccordionItemComponent Title="How do I pay?" IsExpanded="true">By card or bank transfer.</AccordionItemComponent>
    <AccordionItemComponent Title="Can I cancel?">Yes, at any time.</AccordionItemComponent>
</AccordionComponent>
```

By default, opening a section closes the others; `AllowMultiple` keeps them open. Each item has `Title` or `TitleContent`, `ChildContent`, `IsExpanded` (with `@bind-IsExpanded`), `IsDisabled` and `ToggleAsync()`. An item also works without an accordion around it.

### `BreadcrumbComponent`

```razor
<BreadcrumbComponent Items="_trail" />

@code {
    private readonly BreadcrumbItem[] _trail = [new("Home", "/"), new("Orders", "/orders"), new("Order 7")];
}
```

`BreadcrumbItem` takes `Text` and an optional `Href`. The last item is the current page and is never a link. You can also set `Separator` (default `/`) and `AriaLabel`.

### `PaginationComponent`

Pages start at 1. For tables, see the data table's own paging.

```razor
<PaginationComponent TotalItems="240" PageSize="20" CurrentPage="_page" CurrentPageChanged="LoadAsync" />

@code {
    private int _page = 1;

    private async Task LoadAsync(int page)
    {
        _page = page;
        await Task.CompletedTask; // Load that page here.
    }
}
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `CurrentPage` | `int` | `1` | The current page. |
| `TotalItems` | `int` | `0` | Items on all pages. Nothing is shown for 0. |
| `PageSize` | `int` | `10` | Items on a page. |
| `SiblingCount` | `int` | `1` | Page numbers on each side of the current one. |
| `AriaLabel`, `PreviousLabel`, `NextLabel` | `string` | `"Pagination"`, `"Previous page"`, `"Next page"` | Names for screen readers. |

From code: `GoToAsync(page)` and `TotalPages`.

### `StepperComponent`

```razor
<StepperComponent Steps="_steps" CanSelectCompleted="true" @bind-CurrentStep="_step" />

@code {
    private int _step = 1;
    private readonly StepItem[] _steps = [new("Cart"), new("Payment", "Card or transfer"), new("Done")];
}
```

`CurrentStep` counts from 0; set it to the number of steps when everything is done. `CanSelectCompleted` lets the user click back to a finished step. `CompletedLabel` is read out before finished steps.

---

# 📊 Data display

### `DataTableComponent<TItem>`

Shows a list as a table, with sorting and paging in memory.

```razor
<DataTableComponent TItem="Order" Items="_orders" Caption="Recent orders" PageSize="10" OnRowClick="Open">
    <Columns>
        <DataTableColumnComponent Title="Customer" Field="order => order.Customer" IsSortable="true" />
        <DataTableColumnComponent Title="Total" Field="order => order.Total" Format="N2" IsSortable="true" CssClass="text-right" />
        <DataTableColumnComponent Title="Status">
            <BadgeComponent Label="@(context.IsPaid ? "Paid" : "Due")" Type="@(context.IsPaid ? AlertType.Success : AlertType.Warning)" />
        </DataTableColumnComponent>
    </Columns>
</DataTableComponent>

@code {
    private readonly Order[] _orders = [new("Ada", 1200.5m, true), new("Chidi", 80m, false)];

    private void Open(Order order)
    {
    }

    private sealed record Order(string Customer, decimal Total, bool IsPaid);
}
```

| Table parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<TItem>` | empty | The rows. |
| `Columns` | `RenderFragment?` | none | The column definitions. |
| `Caption` | `string?` | none | A heading, which also names the table. |
| `PageSize` | `int` | `0` | Rows on a page. `0` shows them all. |
| `CurrentPage` | `int` | `1` | The page shown. Use `@bind-CurrentPage` to follow it. |
| `IsLoading` | `bool` | `false` | Shows a spinner, or your `LoadingContent`, instead of rows. |
| `EmptyText`, `EmptyContent` | `string`, `RenderFragment?` | `"No records found."` | Shown when there are no rows. |
| `OnRowClick` | `EventCallback<TItem>` | none | Makes rows clickable, also with Enter. |

| Column parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Title` | `string` | `""` | The heading. |
| `Field` | `Func<TItem, object?>?` | none | Reads the value from a row. Needed for sorting. |
| `Format` | `string?` | none | A .NET format string, such as `N2` or `yyyy-MM-dd`. |
| `ChildContent` | `RenderFragment<TItem>?` | none | Custom cell content. The row is `context`. |
| `IsSortable` | `bool` | `false` | Lets the user sort by this column. |
| `IsVisible` | `bool` | `true` | Hides the column. Prefer it to `@if`, which moves a column to the end when it comes back. |

The rows must be distinct objects, because each one is used as its row's key. For lists too large to load at once, fetch one page yourself and use `PaginationComponent`.

### `CardComponent`

Accepts extra attributes.

```razor
<CardComponent Title="Revenue" Subtitle="This month">
    <ChildContent>₦1,200,000</ChildContent>
    <FooterContent>Updated today</FooterContent>
</CardComponent>
```

| Parameter | Type | Default | Meaning |
| --- | --- | --- | --- |
| `Title`, `Subtitle` | `string?` | none | The header's text. |
| `HeaderContent` | `RenderFragment?` | none | Replaces the title and subtitle. |
| `ImageUrl`, `ImageAlt` | `Uri?`, `string` | none | An image across the top, and its description. |
| `ChildContent`, `FooterContent` | `RenderFragment?` | none | The body and footer. |
| `BodyCssClass` | `string` | `"p-4 text-gray-700"` | Replaces the body's classes. |

### `BadgeComponent`

A small label for a status or count. Accepts extra attributes.

```razor
<BadgeComponent Label="Paid" Type="AlertType.Success" />
<BadgeComponent Type="AlertType.Error" IsPill="true">12</BadgeComponent>
```

`IsPill` rounds the ends. `CssClass` replaces only the colours chosen by `Type`.

### `ChipComponent`

A compact tag. It has a remove button if you handle `OnRemove`.

```razor
@foreach (string tag in _tags)
{
    <ChipComponent @key="tag" Label="@tag" OnRemove="() => _tags.Remove(tag)" />
}

@code {
    private readonly List<string> _tags = ["Lagos", "Abuja"];
}
```

`ChildContent` replaces the text; keep `Label` set, because it names the remove button. `RemoveLabel` is the word before it, and `IsDisabled` turns the button off.

### `AvatarComponent`

A picture, or the person's initials when there is no picture or it fails to load.

```razor
<AvatarComponent Name="Ada Lovelace" />
<AvatarComponent Name="Ada Lovelace" ImageUrl="_photo" Size="ComponentSize.Large" />

@code {
    private readonly Uri _photo = new("images/ada.jpg", UriKind.Relative);
}
```

### `TimelineComponent`

```razor
<TimelineComponent Items="_events" />

@code {
    private readonly TimelineItem[] _events =
    [
        new("Order placed", Time: "Monday 09:12"),
        new("Shipped", "With GIG Logistics", "Tuesday 14:30", AlertType.Success),
    ];
}
```

`TimelineItem` takes `Title`, `Description`, `Time` (already formatted) and `Type`. Set `ItemTemplate` to draw each event yourself.

### `DividerComponent`

```razor
<DividerComponent />
<DividerComponent Label="or" />
<div class="flex">Left<DividerComponent IsVertical="true" />Right</div>
```

A vertical divider needs a flex row around it.

---

# 🧱 Layout helpers

### `FragmentComponent`

A `<div>` with a class and style.

```razor
<FragmentComponent CssClass="p-4 border" Style="background: #f0f0f0">
    <h4>Any content</h4>
</FragmentComponent>
```

You can pass the content as `Content` instead, which wins if both are set.

### `ContainerComponent` and `ContainerStatesComponent`

Switch between loading, content and error.

```razor
<ContainerComponent State="_state" Error="Could not load the page.">
    <Content><p>Welcome home!</p></Content>
</ContainerComponent>

<ContainerStatesComponent State="_state">
    <LoadingFragment><SkeletonComponent /></LoadingFragment>
    <ContentFragment><p>Welcome home!</p></ContentFragment>
    <ErrorFragment><AlertComponent Type="AlertType.Error" Message="Could not load the page." /></ErrorFragment>
</ContainerStatesComponent>

@code {
    private CurrentComponentState _state = CurrentComponentState.Loading;
}
```

`CurrentComponentState` is `Loading`, `Content` or `Error`. `ContainerComponent` shows "Loading..." and plain error text; use `ContainerStatesComponent` for your own.

---

# 🔌 Services

### `INavigationProvider`

A testable wrapper around `NavigationManager` and the browser's history. Register it with `AddNavigationProvider()`.

```razor
@using KlinUtils.Blazor.Providers.Navigation
@inject INavigationProvider Navigation

<button @onclick="GoAsync">Go</button>

@code {
    private async Task GoAsync()
    {
        string address = Navigation.ToAbsoluteUrl("api/user");
        Navigation.NavigateTo("dashboard", isInternalUrl: true, forceLoad: true);
        Navigation.NavigateTo("https://example.com", isInternalUrl: false);
        await Navigation.BackAsync();
    }
}
```

| Member | Meaning |
| --- | --- |
| `NavigateTo(route, isInternalUrl, forceLoad, replace)` | Goes to a page. Set `isInternalUrl` to `false` for another site. |
| `NavigateTo(route, navigationOptions)` | The same, with Blazor's `NavigationOptions`. |
| `BackAsync()`, `ForwardAsync()`, `GotoAsync(delta)` | Move through the browser's history. |
| `RefreshAsync()` | Reloads the page. |
| `ToAbsoluteUrl(path)` | Adds the app's base address. |
| `BaseUrl`, `Uri`, `RelativePath`, `NavigationManager` | The current address, and the wrapped object. |

### `IStorageProvider`

Keeps values as JSON in the browser's session storage, until the tab is closed. Register it with `AddStorageProvider()`.

```razor
@using KlinUtils.Blazor.Providers.Storage
@inject IStorageProvider Storage

@code {
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await Storage.SetAsync("cart", new[] { 1, 2, 3 });
            int[]? cart = await Storage.GetAsync<int[]>("cart"); // null if missing
            await Storage.DeleteAsync("cart");
        }
    }
}
```

Both services use JavaScript, so call them from an event handler or `OnAfterRenderAsync`, not while the page is prerendering.

---

# 🧪 Testing

The components are tested with [bUnit](https://bunit.dev). In your own bUnit tests, components that load the library's script (drawer, confirm dialog, focus trap, dropdown menu, tabs and autocomplete) need this setup:

```csharp
JSInterop.Mode = JSRuntimeMode.Loose;
JSInterop.SetupModule("./_content/KlinUtils.Blazor/klinutils.js").Mode = JSRuntimeMode.Loose;
```

# 🛠️ Contributing

`wwwroot/klinutils.css` is generated from the class names in the components. After changing any of them, rebuild it with Node.js 20 or later and commit the result:

```bash
cd styles && npm ci && npm run build
```

# 📄 License

This project is licensed under the [MIT License](https://github.com/aweklin/KlinUtils/blob/main/LICENSE).

# 💬 Support / Feedback

Made with ❤️ by [Akeem Aweda](https://github.com/aweklin). GitHub repo: [github.com/aweklin/KlinUtils](https://github.com/aweklin/KlinUtils). Feature ideas, issues, and contributions welcome.

If KlinUtils.Blazor helps you build better UIs, give it a ⭐ on GitHub and share the love!
