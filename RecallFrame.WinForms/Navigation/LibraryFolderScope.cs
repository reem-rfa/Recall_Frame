using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;

namespace RecallFrame.WinForms.Navigation;

public sealed class LibraryFolderScope(ISourceRepository sources)
{
    public bool CurrentFolderOnly { get; set; }

    public async Task<LibraryFolderSelection> GetSelectionAsync()
    {
        bool currentOnly = CurrentFolderOnly;
        return new LibraryFolderSelection(currentOnly,
            currentOnly ? await sources.GetCurrentAsync() : null);
    }
}

public readonly record struct LibraryFolderSelection(bool CurrentOnly, ScreenshotSource? Source)
{
    // Zero represents Current Folder without a configured source. Null is All Folders.
    public int? SourceId => CurrentOnly ? Source?.SourceId ?? 0 : null;
    public string Caption => CurrentOnly ? "Current Folder" : "All Folders";

    public bool Includes(ScreenshotItem item)
    {
        if (!File.Exists(item.FilePath))
            return false;
        if (!CurrentOnly)
            return true;
        if (Source is null || string.IsNullOrWhiteSpace(Source.FolderPath))
            return false;

        string relative = Path.GetRelativePath(Source.FolderPath, item.FilePath);
        return !Path.IsPathRooted(relative) && relative != ".." &&
            !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) &&
            (Source.IncludeSubfolders || string.IsNullOrEmpty(Path.GetDirectoryName(relative)));
    }
}
