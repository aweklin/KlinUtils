using System.Globalization;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// An area to drop files on, or click to choose them. Choosing again replaces the earlier files.
/// </summary>
public sealed partial class FileDropComponent : ComponentBase
{
    private readonly List<string> _errors = [];

    [Parameter]
    public IReadOnlyList<IBrowserFile> Files { get; set; } = [];

    [Parameter]
    public EventCallback<IReadOnlyList<IBrowserFile>> FilesChanged { get; set; }

    /// <summary>
    /// Gets or sets the allowed file types, separated by commas, such as ".pdf,image/*". Also check the content on your server.
    /// </summary>
    [Parameter]
    public string? Accept { get; set; }

    /// <summary>
    /// Gets or sets the largest file allowed, in bytes. Pass the same number to OpenReadStream, which stops at 500 KB by default.
    /// </summary>
    [Parameter]
    public long MaxFileSize { get; set; } = 10 * 1024 * 1024;

    [Parameter]
    public int MaxFiles { get; set; } = 1;

    [Parameter]
    public string Label { get; set; } = "Drop files here or click to browse";

    [Parameter]
    public string? HelpText { get; set; }

    /// <summary>
    /// Gets or sets custom content for the drop area. It is decorative: the label is what screen readers announce.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Gets or sets the error for a file of the wrong type. {0} is the file name.
    /// </summary>
    [Parameter]
    public string WrongTypeText { get; set; } = "{0} is not an accepted file type.";

    /// <summary>
    /// Gets or sets the error for a file that is too large. {0} is the file name and {1} the limit.
    /// </summary>
    [Parameter]
    public string TooLargeText { get; set; } = "{0} is larger than {1}.";

    /// <summary>
    /// Gets or sets the error for choosing too many files. {0} is the limit.
    /// </summary>
    [Parameter]
    public string TooManyText { get; set; } = "You can choose up to {0} file(s).";

    [Parameter]
    public string RemoveLabel { get; set; } = "Remove";

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "rounded-lg border-2 border-dashed border-gray-300 px-6 py-10 text-center hover:border-green-600 focus-within:border-green-600";

    private static string FormatSize(long bytes)
    {
        return bytes switch
        {
            < 1024 => string.Create(CultureInfo.CurrentCulture, $"{bytes} B"),
            < 1024 * 1024 => string.Create(CultureInfo.CurrentCulture, $"{bytes / 1024d:0.#} KB"),
            _ => string.Create(CultureInfo.CurrentCulture, $"{bytes / (1024d * 1024):0.#} MB"),
        };
    }

    private static string Describe(string text, params object[] values)
    {
        return string.Format(CultureInfo.CurrentCulture, text, values);
    }

    private bool IsAccepted(IBrowserFile file)
    {
        return string.IsNullOrWhiteSpace(Accept) ||
            Accept.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Any(type =>
                type[0] == '.'
                    ? file.Name.EndsWith(type, StringComparison.OrdinalIgnoreCase)
                    : type.EndsWith("/*", StringComparison.Ordinal)
                        ? file.ContentType.StartsWith(type[..^1], StringComparison.OrdinalIgnoreCase)
                        : file.ContentType.Equals(type, StringComparison.OrdinalIgnoreCase));
    }

    private Task OnFilesChangedAsync(InputFileChangeEventArgs e)
    {
        _errors.Clear();
        if (e.FileCount == 0)
        {
            return Task.CompletedTask;
        }

        if (e.FileCount > MaxFiles)
        {
            _errors.Add(Describe(TooManyText, MaxFiles));

            // The browser has already let go of the earlier files, so they can no longer be read.
            return SetFilesAsync([]);
        }

        List<IBrowserFile> accepted = [];
        foreach (IBrowserFile file in e.GetMultipleFiles(MaxFiles))
        {
            if (!IsAccepted(file))
            {
                _errors.Add(Describe(WrongTypeText, file.Name));
            }
            else if (file.Size > MaxFileSize)
            {
                _errors.Add(Describe(TooLargeText, file.Name, FormatSize(MaxFileSize)));
            }
            else
            {
                accepted.Add(file);
            }
        }

        return SetFilesAsync(accepted);
    }

    private Task RemoveAsync(IBrowserFile file)
    {
        return SetFilesAsync([.. Files.Where(other => other != file)]);
    }

    private Task SetFilesAsync(IReadOnlyList<IBrowserFile> files)
    {
        Files = files;
        return FilesChanged.InvokeAsync(files);
    }
}