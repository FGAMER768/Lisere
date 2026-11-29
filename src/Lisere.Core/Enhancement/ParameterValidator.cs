namespace Lisere.Core.Enhancement;

public enum ParameterWarningCode
{
    RecoverDetailsAboveGuidance,
    DehaloPastSweetSpot,
    HighSharpenWithHighDetail,
    HeavyCompressionWithHeavyDetail,
    DetailIgnoredByUpscalingEngine
}

public readonly record struct ParameterWarning(
    ParameterWarningCode Code,
    double PrimaryValue,
    double SecondaryValue = 0.0);

public static class ParameterValidator
{
    public static IReadOnlyList<ParameterWarning> Validate(
        EnhancementParameters parameters,
        bool detailIgnored = false)
    {
        var p = parameters.Clamp();
        var warnings = new List<ParameterWarning>(5);

        // Un moteur qui agrandit ignore la récupération de détail : le dire
        // plutôt que laisser croire qu'elle s'applique.
        if (detailIgnored && p.RecoverDetails > 0.0)
        {
            warnings.Add(new(
                ParameterWarningCode.DetailIgnoredByUpscalingEngine,
                p.RecoverDetails));
        }

        if (p.RecoverDetails > EnhancementTuning.Validation.RecoverDetailsThreshold)
        {
            warnings.Add(new(
                ParameterWarningCode.RecoverDetailsAboveGuidance,
                p.RecoverDetails));
        }

        if (p.Dehalo > EnhancementTuning.Validation.DehaloThreshold)
        {
            warnings.Add(new(
                ParameterWarningCode.DehaloPastSweetSpot,
                p.Dehalo));
        }

        if (p.Sharpen > EnhancementTuning.Validation.SharpenThreshold &&
            p.RecoverDetails > EnhancementTuning.Validation.SharpenDetailThreshold)
        {
            warnings.Add(new(
                ParameterWarningCode.HighSharpenWithHighDetail,
                p.Sharpen,
                p.RecoverDetails));
        }

        if (p.FixCompression > EnhancementTuning.Validation.CompressionThreshold &&
            p.RecoverDetails > EnhancementTuning.Validation.CompressionDetailThreshold)
        {
            warnings.Add(new(
                ParameterWarningCode.HeavyCompressionWithHeavyDetail,
                p.FixCompression,
                p.RecoverDetails));
        }

        return warnings;
    }
}
