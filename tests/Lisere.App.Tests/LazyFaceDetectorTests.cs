using System.IO;
using Lisere.Core.Imaging;
using Lisere.Services;

namespace Lisere.App.Tests;

public class LazyFaceDetectorTests
{
    [Fact]
    public void ACorruptModelDegradesToNoFaces()
    {
        var root = Path.Combine(Path.GetTempPath(), $"lisere-yunet-{Guid.NewGuid():N}");
        var onnx = Path.Combine(root, "onnx");

        try
        {
            Directory.CreateDirectory(onnx);
            File.WriteAllText(Path.Combine(root, "catalog.json"), "{}");
            File.WriteAllBytes(Path.Combine(onnx, "face_detection_yunet_2023mar.onnx"), [1, 2, 3, 4]);

            using var detector = new LazyFaceDetector(root);

            Assert.Empty(detector.Detect(new RgbImage(64, 64)));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
