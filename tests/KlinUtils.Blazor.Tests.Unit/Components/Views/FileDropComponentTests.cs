using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components.Forms;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class FileDropComponentTests : BunitContext
{
    private IReadOnlyList<IBrowserFile> _files = [];

    [Fact]
    public void ShouldAcceptAndRemoveFiles()
    {
        IRenderedComponent<FileDropComponent> cut = RenderDrop(2);

        cut.FindComponent<InputFile>().UploadFiles(
            InputFileContent.CreateFromText("a", "a.pdf"),
            InputFileContent.CreateFromText("b", "b.png", contentType: "image/png"));
        _files.Select(file => file.Name).Should().Equal("a.pdf", "b.png");

        cut.Find("[aria-label='Remove a.pdf']").Click();
        _files.Select(file => file.Name).Should().Equal("b.png");
    }

    [Fact]
    public void ShouldRejectWrongTypeSizeAndCount()
    {
        IRenderedComponent<FileDropComponent> cut = RenderDrop(2);

        cut.FindComponent<InputFile>().UploadFiles(
            InputFileContent.CreateFromText("x", "x.exe"),
            InputFileContent.CreateFromText(new string('y', 50), "y.pdf"));
        cut.Find("[role=alert]").TextContent.Should().Contain("x.exe is not an accepted file type.").And.Contain("y.pdf is larger than 10 B.");
        _files.Should().BeEmpty();

        cut.FindComponent<InputFile>().UploadFiles(
            InputFileContent.CreateFromText("1", "1.pdf"),
            InputFileContent.CreateFromText("2", "2.pdf"),
            InputFileContent.CreateFromText("3", "3.pdf"));
        cut.Find("[role=alert]").TextContent.Should().Contain("up to 2");
    }

    private IRenderedComponent<FileDropComponent> RenderDrop(int maxFiles)
    {
        return Render<FileDropComponent>(p => p
            .Add(c => c.Accept, ".pdf, image/*")
            .Add(c => c.MaxFileSize, 10)
            .Add(c => c.MaxFiles, maxFiles)
            .Add(c => c.FilesChanged, files => _files = files));
    }
}