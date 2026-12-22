using BattleBoosts.Core;
using BattleBoosts.Data;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Boosts;

internal static class TraitInfluence
{
    // Rounds the whole-number trait bonuses (Generosity uses) half away from zero.
    private const float RoundingHalf = 0.5f;

    private static int ClampStep(int strengthStep) =>
        strengthStep < ModConfiguration.TraitInfluenceStrengthMin ? ModConfiguration.TraitInfluenceStrengthMin
        : strengthStep > ModConfiguration.TraitInfluenceStrengthMax ? ModConfiguration.TraitInfluenceStrengthMax
        : strengthStep;

    public static float SignedFraction(int traitLevel, int strengthStep) => Balance.TraitStrengthSteps[ClampStep(strengthStep)] * (traitLevel / Balance.MaxTraitLevel);

    public static float Rider(int traitLevel, int strengthStep) =>
        traitLevel >= 0 ? 0f : -SignedFraction(traitLevel, strengthStep) * Balance.NegativeTraitRiderFactor;

    public static float NormalCap(int strengthStep) => Balance.TraitStrengthSteps[ClampStep(strengthStep)];

    public static float OverdriveCap(int strengthStep) => Balance.TraitOverdriveSteps[ClampStep(strengthStep)];

    public static int BonusCount(int traitLevel, int strengthStep)
    {
        float raw = traitLevel * Balance.TraitAdditiveSteps[ClampStep(strengthStep)];
        return raw >= 0f ? (int)(raw + RoundingHalf) : -(int)(RoundingHalf - raw);
    }

    public static float ScaleDirect(float baseValue, int traitLevel, int strengthStep, float min, float max) =>
        MathF.Clamp(baseValue * (1f + SignedFraction(traitLevel, strengthStep)), min, max);

    public static float ScaleInverse(float baseValue, int traitLevel, int strengthStep, float min, float max) =>
        MathF.Clamp(baseValue * (1f - SignedFraction(traitLevel, strengthStep)), min, max);
}