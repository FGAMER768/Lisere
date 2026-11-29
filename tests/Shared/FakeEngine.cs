using Lisere.Ai.Enhancement;
using Lisere.Core.Imaging;

namespace Lisere.TestSupport;

/// <summary>
/// The single frame engine double: records calls, can be slow, unavailable,
/// fail at a given frame, report tiles or carry a cost measurement.
/// </summary>
public sealed class FakeEngine(
    string id = "test.engine",
    EnhancementEngineFamily family = EnhancementEngineFamily.Classical,
    bool available = true,
    double secondsPerMegapixel = 0,
    TimeSpan? delay = null,
    int throwOnFrame = -1,
    bool cloneResult = true,
    bool honorCancellation = false,
    bool photoOnly = false) : IFrameEnhancer
{
    public string Id => id;

    public string DisplayName => "Moteur de test";

    public EnhancementEngineFamily Family => family;

    public string Description => "Moteur de test.";

    public bool IsAvailable => available;

    public string? UnavailableReason => available ? null : "modèle absent";

    public int NativeScale => 1;

    public bool IsPhotoOnly => photoOnly;

    public double SecondsPerMegapixel => secondsPerMegapixel;

    public EngineCalibrationKey? CalibrationKey { get; init; }

    public string? ActiveProvider { get; init; }

    /// <summary>Avancements rapportés pendant Enhance, pour les moteurs à tuiles.</summary>
    public double[] Progress { get; init; } = [];

    public EngineMeasurement? Measurement { get; init; }

    public FrameEnhancementRequest? LastRequest { get; private set; }

    public EngineMeasurement? LastMeasurement { get; private set; }

    public List<byte> FirstPixels { get; } = [];

    public int Calls { get; private set; }

    public Exception? Failure { get; private set; }

    public RgbImage Enhance(
        RgbImage source,
        FrameEnhancementRequest request,
        CancellationToken cancellationToken)
    {
        if (FirstPixels.Count == throwOnFrame)
        {
            Failure = new InvalidOperationException("moteur en échec");
            throw Failure;
        }

        LastRequest = request;
        Calls++;

        if (delay is { } wait)
        {
            Thread.Sleep(wait);
        }

        if (honorCancellation)
        {
            cancellationToken.ThrowIfCancellationRequested();
        }

        foreach (var percent in Progress)
        {
            request.Progress?.Report(percent);
        }

        LastMeasurement = Measurement;
        FirstPixels.Add(source.Pixels[0]);
        return cloneResult ? source.Clone() : source;
    }

    public void Dispose()
    {
    }
}
