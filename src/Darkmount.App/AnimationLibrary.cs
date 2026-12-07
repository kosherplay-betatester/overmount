namespace Darkmount.App;

/// <summary>
/// Keeps the dock's animation source (a GIF, video, picture or folder of pictures) inside OverMount's own folder, so
/// cleaning up Downloads or moving the original doesn't leave the dock with nothing to show.
/// </summary>
public static class AnimationLibrary
{
    static readonly string[] Pictures = [".png", ".jpg", ".jpeg", ".bmp", ".gif", ".webp"];
    const long MaxBytes = 2L * 1024 * 1024 * 1024;

    public static string Folder { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OverMount", "animations");

    /// <summary>
    /// A copy of <paramref name="path"/> in <see cref="Folder"/> (made once; an identical copy is reused). Returns the
    /// path unchanged when it is already there, missing, too big (over 2 GB) or can't be copied.
    /// </summary>
    public static string? Keep(string? path, string? root = null)
    {
        root ??= Folder;
        if (string.IsNullOrWhiteSpace(path)) return path;
        try
        {
            var full = Path.GetFullPath(path.Trim());
            if (full.StartsWith(Path.GetFullPath(root).TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase)) return full;
            if (File.Exists(full)) return KeepFile(full, root);
            if (Directory.Exists(full)) return KeepFolder(full, root);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Log.Write($"Keeping a copy of the animation failed: {e.Message}");
        }
        return path;
    }

    static string KeepFile(string file, string root)
    {
        var info = new FileInfo(file);
        if (info.Length > MaxBytes) return file;
        Directory.CreateDirectory(root);
        var target = Path.Combine(root, info.Name);
        for (int i = 2; File.Exists(target); i++)
        {
            if (new FileInfo(target).Length == info.Length) return target; // already kept
            target = Path.Combine(root, $"{Path.GetFileNameWithoutExtension(info.Name)} ({i}){info.Extension}");
        }
        File.Copy(file, target);
        Log.Write($"Kept a copy of the animation in {target}");
        return target;
    }

    static string KeepFolder(string folder, string root)
    {
        var files = Directory.GetFiles(folder).Where(f => Pictures.Contains(Path.GetExtension(f).ToLowerInvariant())).ToList();
        if (files.Count == 0 || files.Sum(f => new FileInfo(f).Length) > MaxBytes) return folder;
        var name = new DirectoryInfo(folder).Name;
        var target = Path.Combine(root, name);
        for (int i = 2; Directory.Exists(target) && Directory.GetFiles(target).Length != files.Count; i++)
            target = Path.Combine(root, $"{name} ({i})");
        Directory.CreateDirectory(target);
        foreach (var f in files)
        {
            var to = Path.Combine(target, Path.GetFileName(f));
            if (!File.Exists(to)) File.Copy(f, to);
        }
        Log.Write($"Kept a copy of the animation folder in {target}");
        return target;
    }
}
