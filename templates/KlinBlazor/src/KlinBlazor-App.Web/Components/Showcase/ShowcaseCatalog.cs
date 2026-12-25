using KlinBlazor_App.Web.Components.Showcase.Demos;

namespace KlinBlazor_App.Web.Components.Showcase;

/// <summary>
/// Every component in the gallery. Add your own here to show them beside the library's.
/// </summary>
public static class ShowcaseCatalog
{
    public static IReadOnlyList<ShowcaseEntry> Entries { get; } =
    [
        new("text-field", "Text field", "Form inputs", "One line of text, such as a name or an email address.", ["TextFieldComponent"], "textfieldcomponent", [new(typeof(TextFieldDemo))]),
        new("number-field", "Number field", "Form inputs", "A number in the reader's own format, with or without decimals.", ["NumberTextFieldComponent"], "numbertextfieldcomponentt", [new(typeof(NumberTextFieldDemo))]),
        new("text-area", "Text area", "Form inputs", "Several lines of text.", ["TextAreaComponent"], "textareacomponent", [new(typeof(TextAreaDemo))]),
        new("password", "Password", "Form inputs", "A password, with a button to show what was typed.", ["PasswordFieldComponent"], "passwordfieldcomponent", [new(typeof(PasswordFieldDemo))]),
        new("search", "Search", "Form inputs", "A search box that waits for a pause in typing.", ["SearchFieldComponent"], "searchfieldcomponent", [new(typeof(SearchFieldDemo))]),
        new("select", "Select", "Form inputs", "One choice from a short list.", ["SelectComponent"], "selectcomponentt", [new(typeof(SelectDemo))]),
        new("autocomplete", "Autocomplete", "Form inputs", "One choice from a long list, found by typing.", ["AutocompleteComponent"], "autocompletecomponentt", [new(typeof(AutocompleteDemo), "Options in memory"), new(typeof(AutocompleteServerDemo), "Options from a server")]),
        new("multi-select", "Multi-select", "Form inputs", "Several choices from a list.", ["MultiSelectComponent"], "multiselectcomponentt", [new(typeof(MultiSelectDemo))]),
        new("checkbox", "Checkbox", "Form inputs", "Something to agree to or tick off.", ["CheckboxComponent"], "checkboxcomponent", [new(typeof(CheckboxDemo))]),
        new("switch", "Switch", "Form inputs", "A setting that is on or off.", ["SwitchComponent"], "switchcomponent", [new(typeof(SwitchDemo))]),
        new("radio-group", "Radio group", "Form inputs", "One choice, with every option in view.", ["RadioGroupComponent"], "radiogroupcomponentt", [new(typeof(RadioGroupDemo))]),
        new("slider", "Slider", "Form inputs", "A number from a range, by dragging.", ["SliderComponent"], "slidercomponent", [new(typeof(SliderDemo))]),
        new("rating", "Rating", "Form inputs", "A number of stars, to give or to show.", ["RatingComponent"], "ratingcomponent", [new(typeof(RatingDemo))]),
        new("date", "Date", "Form inputs", "A single date.", ["DateOnlyComponent"], "dateonlycomponent", [new(typeof(DateOnlyDemo))]),
        new("time", "Time", "Form inputs", "A time of day.", ["TimeOnlyComponent"], "timeonlycomponent", [new(typeof(TimeOnlyDemo))]),
        new("date-range", "Date range", "Form inputs", "A start and an end date that never cross.", ["DateRangeComponent"], "daterangecomponent", [new(typeof(DateRangeDemo))]),
        new("file", "File", "Form inputs", "One file to upload.", ["FileComponent"], "filecomponent", [new(typeof(FileDemo))]),
        new("file-drop", "File drop", "Form inputs", "Files to drop or browse for, checked before upload.", ["FileDropComponent"], "filedropcomponent", [new(typeof(FileDropDemo))]),
        new("form-field", "Form field", "Form inputs", "A label, help text and an error around any input.", ["FormFieldComponent"], "formfieldcomponent", [new(typeof(FormFieldDemo), "Label and help"), new(typeof(ValidationDemo), "Inside a form with validation")]),

        new("button", "Button", "Buttons and menus", "Starts an action or submits a form.", ["ButtonComponent"], "buttoncomponent", [new(typeof(ButtonDemo))]),
        new("copy-button", "Copy button", "Buttons and menus", "Copies text and says so.", ["CopyButtonComponent"], "copybuttoncomponent", [new(typeof(CopyButtonDemo))]),
        new("dropdown-menu", "Dropdown menu", "Buttons and menus", "A button that opens a list of actions.", ["DropdownMenuComponent", "DropdownMenuItemComponent"], "dropdownmenucomponent", [new(typeof(DropdownMenuDemo))]),

        new("toast", "Toast", "Feedback", "A short message in the corner that leaves by itself.", ["ToastContainerComponent", "ToastComponent"], "toastcontainercomponent-and-itoastservice", [new(typeof(ToastDemo))]),
        new("alert", "Alert", "Feedback", "A message that stays in the page.", ["AlertComponent"], "alertcomponent", [new(typeof(AlertDemo))]),
        new("progress-bar", "Progress bar", "Feedback", "How far along something is.", ["ProgressBarComponent"], "progressbarcomponent", [new(typeof(ProgressBarDemo))]),
        new("spinner", "Spinner", "Feedback", "Something is happening, with no known end.", ["SpinnerComponent"], "spinnercomponent", [new(typeof(SpinnerDemo))]),
        new("skeleton", "Skeleton", "Feedback", "The shape of content that is still loading.", ["SkeletonComponent"], "skeletoncomponent", [new(typeof(SkeletonDemo))]),
        new("empty-state", "Empty state", "Feedback", "What to do when there is nothing to show.", ["EmptyStateComponent"], "emptystatecomponent", [new(typeof(EmptyStateDemo))]),

        new("modal-dialog", "Modal dialog", "Overlays", "Any content over the page.", ["ModalDialogComponent"], "modaldialogcomponent", [new(typeof(ModalDialogDemo))]),
        new("confirm-dialog", "Confirm dialog", "Overlays", "Asks before doing something, and waits for the answer.", ["ConfirmDialogComponent"], "confirmdialogcomponent", [new(typeof(ConfirmDialogDemo))]),
        new("drawer", "Drawer", "Overlays", "A panel from any edge of the screen.", ["DrawerComponent"], "drawercomponent", [new(typeof(DrawerDemo))]),
        new("popover", "Popover", "Overlays", "A small panel beside its button.", ["PopoverComponent"], "popovercomponent", [new(typeof(PopoverDemo))]),
        new("tooltip", "Tooltip", "Overlays", "A hint on hover or focus.", ["TooltipComponent"], "tooltipcomponent", [new(typeof(TooltipDemo))]),
        new("focus-trap", "Focus trap", "Overlays", "Keeps the keyboard inside your own overlay.", ["FocusTrapComponent"], "focustrapcomponent", [new(typeof(FocusTrapDemo))]),

        new("tabs", "Tabs", "Navigation", "Views that share one place on the page.", ["TabsComponent", "TabComponent"], "tabscomponent", [new(typeof(TabsDemo))]),
        new("accordion", "Accordion", "Navigation", "Sections that open and close.", ["AccordionComponent", "AccordionItemComponent"], "accordioncomponent", [new(typeof(AccordionDemo))]),
        new("breadcrumb", "Breadcrumb", "Navigation", "Where this page sits, and the way back.", ["BreadcrumbComponent"], "breadcrumbcomponent", [new(typeof(BreadcrumbDemo))]),
        new("pagination", "Pagination", "Navigation", "Moves through a long list page by page.", ["PaginationComponent"], "paginationcomponent", [new(typeof(PaginationDemo))]),
        new("stepper", "Stepper", "Navigation", "Progress through a task with several steps.", ["StepperComponent"], "steppercomponent", [new(typeof(StepperDemo))]),

        new("data-table", "Data table", "Data display", "Rows with sorting, paging and clicks.", ["DataTableComponent", "DataTableColumnComponent"], "datatablecomponenttitem", [new(typeof(DataTableDemo), "Sorting, paging and row clicks"), new(typeof(DataTableStatesDemo), "Loading and empty")]),
        new("card", "Card", "Data display", "A box with a heading and a footer.", ["CardComponent"], "cardcomponent", [new(typeof(CardDemo))]),
        new("badge", "Badge", "Data display", "A status or a count.", ["BadgeComponent"], "badgecomponent", [new(typeof(BadgeDemo))]),
        new("chip", "Chip", "Data display", "A tag, with or without a remove button.", ["ChipComponent"], "chipcomponent", [new(typeof(ChipDemo))]),
        new("avatar", "Avatar", "Data display", "A picture of a person, or their initials.", ["AvatarComponent"], "avatarcomponent", [new(typeof(AvatarDemo))]),
        new("timeline", "Timeline", "Data display", "What happened, in order.", ["TimelineComponent"], "timelinecomponent", [new(typeof(TimelineDemo))]),
        new("divider", "Divider", "Data display", "A line between things.", ["DividerComponent"], "dividercomponent", [new(typeof(DividerDemo))]),

        new("fragment", "Fragment", "Layout helpers", "A block with a class and a style.", ["FragmentComponent"], "fragmentcomponent", [new(typeof(FragmentDemo))]),
        new("container", "Container", "Layout helpers", "Switches between loading, content and error.", ["ContainerComponent", "ContainerStatesComponent"], "containercomponent-and-containerstatescomponent", [new(typeof(ContainerDemo), "Built-in messages"), new(typeof(ContainerStatesDemo), "Your own content for each state")]),

        new("navigation-provider", "Navigation provider", "Services", "Moves between pages, and can be replaced in tests.", ["INavigationProvider"], "inavigationprovider", [new(typeof(NavigationProviderDemo))]),
        new("storage-provider", "Storage provider", "Services", "Keeps values in the browser until the tab closes.", ["IStorageProvider"], "istorageprovider", [new(typeof(StorageProviderDemo))]),
    ];

    public static ShowcaseEntry? Find(string slug)
    {
        return Entries.FirstOrDefault(entry => entry.Slug == slug);
    }
}