using Lisere.Ai.Enhancement;
using Lisere.Ai.Models;
using Lisere.Core.Enhancement;
using Lisere.Core.Imaging;

namespace Lisere.Ai.Tests;

/// <summary>
/// The HAT export is a photo model: verified, tiled at 256, aligned on 16 and
/// flagged so the video page never offers it.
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
        Assert.Equal(16, model.Manifest.TileAlign);
        Assert.True(model.Manifest.PhotoOnly);

        using var enhancer = new OnnxRgbSuperResolutionEnhancer(model);
        Assert.True(enhancer.IsAvailable, enhancer.UnavailableReason);
        Assert.True(enhancer.IsPhotoOnly);
    }

    // A hash proves the file is the one we shipped; only a real inference proves
    // the graph runs here. 20 px is off the network's 16-px grid, so this fails
    // with the Reshape error the app hit on real tiles.
    [Fact]
    public void TheModelReallyUpscalesATileOffItsGrid()
    {
        var directory = ModelCatalog.DiscoverDirectory();
        Assert.NotNull(directory);

        var engines = FrameEnhancerCatalog.Create(ModelCatalog.Load(directory));
        try
        {
            var engine = Assert.Single(engines, item => item.Id == "hat-real-x4");

            var source = new RgbImage(20, 20);
            for (var y = 0; y < 20; y++)
            {
                for (var x = 0; x < 20; x++)
                {
                    source[x, y, 0] = (byte)(x * 12);
                    source[x, y, 1] = (byte)(y * 12);
                    source[x, y, 2] = 128;
                }
            }

            var result = engine.Enhance(
                source,
                new FrameEnhancementRequest(EnhancementParameters.Zero, OutputScale: 4),
                CancellationToken.None);

            Assert.Equal(80, result.Width);
            Assert.Equal(80, result.Height);
            Assert.Contains(result.Pixels, value => value > 0);
            Assert.NotNull(engine.ActiveProvider);
        }
        finally
        {
            foreach (var engine in engines)
            {
                engine.Dispose();
            }
        }
    }
}
