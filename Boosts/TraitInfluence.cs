using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Boosts
{
    internal static class TraitInfluence
    {
        private static readonly float[] StrengthSteps = { 0f, 0.15f, 0.30f, 0.50f };
        private static readonly float[] OverdriveSteps = { 0f, 0.25f, 0.50f, 0.75f };
        private static readonly float[] AdditiveSteps = { 0f, 0.5f, 1f, 1.5f };

        private static int ClampStep(int strengthStep) => strengthStep < 0 ? 0 : strengthStep > 3 ? 3 : strengthStep;

        public static float SignedFraction(int traitLevel, int strengthStep)
            => StrengthSteps[ClampStep(strengthStep)] * (traitLevel / 2f);

        public static float Rider(int traitLevel, int strengthStep)
            => traitLevel >= 0 ? 0f : -SignedFraction(traitLevel, strengthStep) * 0.5f;

        public static float NormalCap(int strengthStep) => StrengthSteps[ClampStep(strengthStep)];

        public static float OverdriveCap(int strengthStep) => OverdriveSteps[ClampStep(strengthStep)];

        public static int BonusCount(int traitLevel, int strengthStep)
        {
            int step = ClampStep(strengthStep);
            float raw = traitLevel * AdditiveSteps[step];
            return raw >= 0f ? (int)(raw + 0.5f) : -(int)(0.5f - raw);
        }

        public static float ScaleDirect(float baseValue, int traitLevel, int strengthStep, float min, float max)
            => MathF.Clamp(baseValue * (1f + SignedFraction(traitLevel, strengthStep)), min, max);

        public static float ScaleInverse(float baseValue, int traitLevel, int strengthStep, float min, float max)
            => MathF.Clamp(baseValue * (1f - SignedFraction(traitLevel, strengthStep)), min, max);
    }
}