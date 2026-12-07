using Darkmount.App;

namespace Darkmount.Tests;

public class AnimationLibraryTests
{
    [Fact]
    public void Chosen_animations_are_copied_into_the_app_folder_once()
    {
        Log.Enabled = false;
        var temp = Path.Combine(Path.GetTempPath(), $"om-anim-{Guid.NewGuid():N}");
        var downloads = Path.Combine(temp, "Downloads");
        var root = Path.Combine(temp, "animations");
        Directory.CreateDirectory(downloads);
        try
        {
            var gif = Path.Combine(downloads, "party.gif");
            File.WriteAllBytes(gif, [1, 2, 3]);
            var kept = AnimationLibrary.Keep(gif, root);
            Assert.Equal(Path.Combine(root, "party.gif"), kept);
            Assert.Equal(kept, AnimationLibrary.Keep(gif, root));      // reused, not copied again
            Assert.Equal(kept, AnimationLibrary.Keep(kept, root));     // already inside
            File.Delete(gif);
            Assert.True(File.Exists(kept));                             // survives the Downloads clean-up

            var pics = Path.Combine(downloads, "slides");
            Directory.CreateDirectory(pics);
            File.WriteAllBytes(Path.Combine(pics, "a.png"), [1]);
            File.WriteAllBytes(Path.Combine(pics, "notes.txt"), [1]);
            var folder = AnimationLibrary.Keep(pics, root)!;
            Assert.Equal(["a.png"], Directory.GetFiles(folder).Select(Path.GetFileName));

            Assert.Equal(@"C:\nope\missing.gif", AnimationLibrary.Keep(@"C:\nope\missing.gif", root));
            Assert.Null(AnimationLibrary.Keep(null, root));
        }
        finally { Directory.Delete(temp, recursive: true); }
    }
}
