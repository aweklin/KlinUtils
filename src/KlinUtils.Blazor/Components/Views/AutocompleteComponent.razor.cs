using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A text box that suggests options as the user types. Only an option from the list can be chosen.
/// </summary>
/// <typeparam name="T">The type of the value, such as a string, number or enum.</typeparam>
public sealed partial class AutocompleteComponent<T> : InputComponentBase<T>, IAsyncDisposable
{
    private static readonly string[] ListKeys = ["ArrowDown", "ArrowUp"];
    private static readonly string[] OpenListKeys = ["Enter"];

    private readonly string _listId = Aria.NewId("options");
    private ElementReference _input;
    private ScriptModule? _script;
    private CancellationTokenSource? _search;
    private IReadOnlyList<SelectItem> _matches = [];
    private T _knownValue = default!;
    private string _selectedText = string.Empty;
    private string? _query;
    private int _activeIndex = -1;
    private bool _isOpen;
    private bool _isSearching;

    /// <summary>
    /// Gets or sets the options to filter. Not used when <see cref="SearchProvider"/> is set.
    /// </summary>
    [Parameter]
    public IEnumerable<SelectItem> Items { get; set; } = [];

    /// <summary>
    /// Gets or sets a function that looks up options for the typed text, for example from an API.
    /// </summary>
    [Parameter]
    public Func<string, CancellationToken, Task<IEnumerable<SelectItem>>>? SearchProvider { get; set; }

    /// <summary>
    /// Gets or sets the text for the initial value when <see cref="SearchProvider"/> is used, because the option is not known yet.
    /// </summary>
    [Parameter]
    public string? SelectedText { get; set; }

    [Parameter]
    public int DebounceMilliseconds { get; set; } = 300;

    /// <summary>
    /// Gets or sets the most suggestions to show.
    /// </summary>
    [Parameter]
    public int MaxResults { get; set; } = 50;

    [Parameter]
    public string Placeholder { get; set; } = string.Empty;

    [Parameter]
    public string SearchingText { get; set; } = "Searching...";

    [Parameter]
    public string NoMatchesText { get; set; } = "No matches";

    [Parameter]
    public string CssClass { get; set; } = "w-full mt-1 px-4 py-2 border rounded focus:ring-green-500 focus:border-green-500";

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    public async ValueTask DisposeAsync()
    {
        Dispose();
        if (_script is not null)
        {
            await _script.DisposeAsync().ConfigureAwait(true);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            CancelSearch();
        }

        base.Dispose(disposing);
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        SelectItem? item = Items.FirstOrDefault(item => OptionConverter.Matches(Value, item.Value));
        if (item is not null)
        {
            _selectedText = item.Text;
        }
        else if (string.IsNullOrEmpty(_selectedText) || !EqualityComparer<T>.Default.Equals(Value, _knownValue))
        {
            _selectedText = SelectedText ?? string.Empty;
        }

        _knownValue = Value;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _script = new ScriptModule(JSRuntime);
            await _script.SuppressKeysAsync(_input, ListKeys, OpenListKeys).ConfigureAwait(true);
        }
    }

    private string OptionId(int index)
    {
        return $"{_listId}-{index}";
    }

    private Task OnInputAsync(ChangeEventArgs e)
    {
        _query = e.Value?.ToString() ?? string.Empty;
        return FindMatchesAsync(_query, SearchProvider is null ? 0 : DebounceMilliseconds);
    }

    private Task OpenAsync()
    {
        return _isOpen || IsDisabled ? Task.CompletedTask : FindMatchesAsync(_query ?? string.Empty, 0);
    }

    private async Task FindMatchesAsync(string query, int delay)
    {
        CancelSearch();
        _isOpen = true;
        _activeIndex = -1;

        if (SearchProvider is null)
        {
            _matches = [.. Items.Where(item => item.Text.Contains(query.Trim(), StringComparison.CurrentCultureIgnoreCase)).Take(MaxResults)];
            return;
        }

        _search = new CancellationTokenSource();
        CancellationToken cancellationToken = _search.Token;
        _isSearching = true;
        try
        {
            await Task.Delay(delay, cancellationToken).ConfigureAwait(true);
            IEnumerable<SelectItem> found = await SearchProvider(query, cancellationToken).ConfigureAwait(true);
            cancellationToken.ThrowIfCancellationRequested();
            _matches = [.. found.Take(MaxResults)];
            _isSearching = false;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // A newer search replaced this one, or the list closed.
        }
        catch
        {
            _isSearching = false;
            _matches = [];
            throw;
        }
    }

    private Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        switch (e.Key)
        {
            case "ArrowDown" or "ArrowUp" when !_isOpen:
                return OpenAsync();
            case "ArrowDown" when _matches.Count > 0:
                _activeIndex = (_activeIndex + 1) % _matches.Count;
                break;
            case "ArrowUp" when _matches.Count > 0:
                _activeIndex = _activeIndex <= 0 ? _matches.Count - 1 : _activeIndex - 1;
                break;
            case "Enter" when _isOpen && !_isSearching && _activeIndex >= 0 && _activeIndex < _matches.Count:
                return SelectAsync(_matches[_activeIndex]);
            case "Escape":
                Close();
                break;
            default:
                break;
        }

        return Task.CompletedTask;
    }

    private Task SelectAsync(SelectItem item)
    {
        Close();
        if (!OptionConverter.TryParse(item.Value, out T value))
        {
            return Task.CompletedTask;
        }

        _selectedText = item.Text;
        _knownValue = value;
        return SetValue(value);
    }

    private Task OnBlurAsync()
    {
        bool isCleared = _query is not null && string.IsNullOrWhiteSpace(_query);
        Close();
        if (!isCleared)
        {
            return Task.CompletedTask;
        }

        _selectedText = string.Empty;
        _knownValue = default!;
        return SetValue(default!);
    }

    private void Close()
    {
        CancelSearch();
        _isOpen = false;
        _query = null;
        _activeIndex = -1;
    }

    private void CancelSearch()
    {
        _search?.Cancel();
        _search?.Dispose();
        _search = null;
        _isSearching = false;
    }
}