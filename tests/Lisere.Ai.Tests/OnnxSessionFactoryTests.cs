using System.Runtime.CompilerServices;
using Lisere.Ai.Onnx;
using Microsoft.ML.OnnxRuntime;

namespace Lisere.Ai.Tests;

public class OnnxSessionFactoryTests
{
    public static TheoryData<Exception> ModelFailures => new()
    {
        new DllNotFoundException(),
        new EntryPointNotFoundException(),
        new BadImageFormatException(),
        new IOException(),
        new UnauthorizedAccessException(),
        new InvalidOperationException(),
        new NotSupportedException(),
        new ArgumentException(),
    };

    [Theory]
    [MemberData(nameof(ModelFailures))]
    public void AModelOrRuntimeFailureDegradesToNoFaces(Exception failure) =>
        Assert.True(OnnxSessionFactory.IsModelUnusable(failure));

    [Fact]
    public void AnOnnxRuntimeFailureDegradesToNoFaces() =>
        Assert.True(OnnxSessionFactory.IsModelUnusable(
            // Aucun constructeur public : seul le type compte pour la frontière.
            (Exception)RuntimeHelpers.GetUninitializedObject(typeof(OnnxRuntimeException))));

    [Theory]
    [InlineData(typeof(NullReferenceException))]
    [InlineData(typeof(IndexOutOfRangeException))]
    [InlineData(typeof(OutOfMemoryException))]
    public void AnyOtherDefectReachesTheErrorDialog(Type defect) =>
        Assert.False(OnnxSessionFactory.IsModelUnusable(
            (Exception)Activator.CreateInstance(defect)!));
}
