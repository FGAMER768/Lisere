using Lisere.Ai.Enhancement;
using Lisere.Ai.Models;
using Lisere.Core.Enhancement;
using Lisere.Core.Imaging;

namespace Lisere.Ai.Tests;

/// <summary>
/// The HAT export is a photo model: verified, tiled at 256, flagged so the video
/// page never offers it, and run on the CPU because DirectML rejects its
/// dynamic Reshape.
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
        Assert.True(model.Manifest.CpuOnly);

        using var enhancer = new OnnxRgbSuperResolutionEnhancer(model);
        Assert.True(enhancer.IsAvailable, enhancer.UnavailableReason);
        Assert.True(enhancer.IsPhotoOnly);
    }

    // The hash proves the file is the one we shipped; only a real inference
    // proves the graph runs on this machine.
    [Fact]
    public void TheModelReallyUpscalesASmallTile()
    {
        var directory = ModelCatalog.DiscoverDirectory();
        Assert.NotNull(directory);

        var engines = FrameEnhancerCatalog.Create(ModelCatalog.Load(directory));
        try
        {
            var engine = Assert.Single(engines, item => item.Id == "hat-real-x4");

            var source = new RgbImage(32, 32);
            for (var y = 0; y < 32; y++)
            {
                for (var x = 0; x < 32; x++)
                {
                    source[x, y, 0] = (byte)(x * 8);
                    source[x, y, 1] = (byte)(y * 8);
                    source[x, y, 2] = 128;
                }
            }

            var result = engine.Enhance(
                source,
                new FrameEnhancementRequest(EnhancementParameters.Zero, OutputScale: 4),
                CancellationToken.None);

            Assert.Equal(128, result.Width);
            Assert.Equal(128, result.Height);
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
