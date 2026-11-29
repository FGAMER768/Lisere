using Lisere.Ai.Enhancement;
using Lisere.Ai.Models;

namespace Lisere.Ai.Tests;

/// <summary>
/// The HAT export is a photo model: verified, tiled at 256 and flagged so the
/// video page never offers it.
/// </summary>
public class HatModelTests
{
    [Fact]
    public void ThePhotoModelIsVerifiedAndKeepsToPhotos()
    {
        var directory = ModelCatalog.DiscoverDirectory();
        Assert.NotNull(directory);

        var model = ModelCatalog.Load(directory).Find("hat-real-x4");
        Assert.NotNull(model);
        Assert.True(model.IsRunnable, model.Issue);
        Assert.Equal(4, model.Manifest.Scale);
        Assert.Equal(256, model.Manifest.TileSize);
        Assert.True(model.Manifest.PhotoOnly);

        using var enhancer = new OnnxRgbSuperResolutionEnhancer(model);
        Assert.True(enhancer.IsAvailable, enhancer.UnavailableReason);
        Assert.True(enhancer.IsPhotoOnly);
    }
}
