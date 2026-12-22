using System.Collections.Generic;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using BattleBoosts.Boosts;
using BattleBoosts.Core;
using BattleBoosts.Data;
using BattleBoosts.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.UI;

// BB-FEATURE: Hero encyclopedia page lists the hero's starting boosts, uses, troops affected, duration, cooldown and each boost's strength | gate: setting:EnableThisModification
[ViewModelMixin(nameof(EncyclopediaHeroPageVM.RefreshValues), true)]
public class EncyclopediaHeroPageVMMixin : BaseViewModelMixin<EncyclopediaHeroPageVM>
{
    private const string HintLineSeparator = "\n";
    private const string OneDecimalFormat = "0.#";
    private const string SignedFormat = "+0;-0";
    private const string SignedOneDecimalFormat = "+0.#;-0.#";
    private const float PercentScale = 100f;

    private readonly Hero? _hero;

    public EncyclopediaHeroPageVMMixin(EncyclopediaHeroPageVM vm) : base(vm)
    {
        _hero = vm.Obj as Hero;
        BattleBoostsText = "";
        BattleBoostsInfo = new MBBindingList<StringPairItemVM>();
    }

    [DataSourceProperty]
    public string BattleBoostsText { get; set; }

    [DataSourceProperty]
    public bool IsBattleBoostsVisible { get; set; }

    [DataSourceProperty]
    public MBBindingList<StringPairItemVM> BattleBoostsInfo { get; set; }

    public override void OnRefresh()
    {
        BattleBoostsText = Texts.ModName.ToString();
        BattleBoostsInfo.Clear();
        IsBattleBoostsVisible = false;

        if (_hero == null || !ModSettings.EnableThisModification)
            return;

        IsBattleBoostsVisible = true;

        TraitProfile traits = TraitProfile.Create(_hero);
        int strength = ModSettings.TraitInfluenceStrength;
        int leadership = _hero.GetSkillValue(DefaultSkills.Leadership);
        float leadershipFactor = HeroBoostStats.LeadershipFactor(leadership);

        AddStartingBoostsRow(traits, leadership, strength);
        AddMaxUsesRow(traits, leadership, strength);
        AddTroopsAffectedRow(leadership, leadershipFactor);
        AddDurationRow(traits, strength);
        AddCooldownRow(traits, strength);

        AddSkillDependentRow(BoostType.AttackDamageBoost, traits, leadershipFactor);
        AddSkillDependentRow(BoostType.AttackSpeedBoost, traits, leadershipFactor);
        AddSkillDependentRow(BoostType.DefenceBoost, traits, leadershipFactor);
        AddSkillDependentRow(BoostType.MovementSpeedBoost, traits, leadershipFactor);
        AddMoraleRow(traits, leadership);
        AddHealthRegenRow(traits, leadership);
    }

    private void AddStartingBoostsRow(TraitProfile traits, int leadership, int strength)
    {
        int maxUses = HeroBoostStats.MaxUsesPerType(leadership, traits);
        int ageBase = LeaderHandler.ResolveStartingBoostCount(_hero!.Age);
        int genBonus = TraitInfluence.BonusCount(traits.Generosity, strength);
        int total = HeroBoostStats.StartingBoosts(_hero, traits, maxUses);

        List<string> lines = [Texts.StartingBoostsHint.ToString(), Texts.AgeLine(((int)_hero.Age).ToString(), ageBase.ToString()).ToString()];
        if (genBonus != 0)
            lines.Add(TraitLine(TraitKind.Generosity, traits.Generosity, FormatSigned(genBonus)));

        AddRow(Texts.StartingBoosts.ToString(), total.ToString(), lines);
    }

    private void AddMaxUsesRow(TraitProfile traits, int leadership, int strength)
    {
        int baseUses = MathF.Min(LeaderHandler.ResolveMaxUsesForSkill(leadership), ModSettings.MaxUsesPerBoostType);
        int genBonus = TraitInfluence.BonusCount(traits.Generosity, strength);
        int total = HeroBoostStats.MaxUsesPerType(leadership, traits);

        List<string> lines = [Texts.MaxUsesHint.ToString(), Texts.LeadershipLine(leadership.ToString(), baseUses.ToString()).ToString()];
        if (genBonus != 0)
            lines.Add(TraitLine(TraitKind.Generosity, traits.Generosity, FormatSigned(genBonus)));

        AddRow(Texts.MaxUsesPerBoost.ToString(), total.ToString(), lines);
    }

    private void AddTroopsAffectedRow(int leadership, float leadershipFactor)
    {
        string value = Texts.Percent(((int)MathF.Round(leadershipFactor * PercentScale)).ToString()).ToString();
        string hint = Texts.TroopsAffectedHint(leadership.ToString(), ModSettings.SkillLevelForMaximumBoost.ToString()).ToString();
        AddRow(Texts.TroopsAffected.ToString(), value, [hint]);
    }

    private void AddDurationRow(TraitProfile traits, int strength)
    {
        List<string> lines = [Texts.DurationHint(ModSettings.BoostDuration.ToString(OneDecimalFormat)).ToString()];
        float calcFraction = TraitInfluence.SignedFraction(traits.Calculating, strength);
        if (calcFraction != 0f)
            lines.Add(TraitLine(TraitKind.Calculating, traits.Calculating, FormatSignedPercent(calcFraction)));

        AddRow(Texts.BoostDuration.ToString(), FormatSeconds(HeroBoostStats.Duration(traits)), lines);
    }

    private void AddCooldownRow(TraitProfile traits, int strength)
    {
        List<string> lines = [Texts.CooldownHint(ModSettings.BoostCooldown.ToString(OneDecimalFormat)).ToString()];
        float honorFraction = TraitInfluence.SignedFraction(traits.Honor, strength);
        if (honorFraction != 0f)
            lines.Add(TraitLine(TraitKind.Honor, traits.Honor, FormatSignedPercent(-honorFraction)));

        AddRow(Texts.BoostCooldown.ToString(), FormatSeconds(HeroBoostStats.Cooldown(traits)), lines);
    }

    private void AddSkillDependentRow(BoostType boostType, TraitProfile traits, float leadershipFactor)
    {
        List<TraitContribution> breakdown = [];
        float effectiveMaxBonus = HeroBoostStats.EffectiveMaxBonus(boostType, traits, breakdown);
        int minPct = (int)MathF.Round(HeroBoostStats.BonusFraction(effectiveMaxBonus, leadershipFactor, 0f) * PercentScale);
        int maxPct = (int)MathF.Round(HeroBoostStats.BonusFraction(effectiveMaxBonus, leadershipFactor, 1f) * PercentScale);

        string value = Texts.BonusRange(minPct.ToString(), maxPct.ToString()).ToString();

        List<string> lines = [Texts.SkillBoostHint(ModSettings.SkillLevelForMaximumBoost.ToString()).ToString()];
        if (breakdown.Count == 0)
            lines.Add(Texts.NoTraitInfluence.ToString());
        for (int i = 0; i < breakdown.Count; i++)
            lines.Add(TraitLine(breakdown[i]));

        AddRow(boostType.GetDisplayName(), value, lines);
    }

    private void AddMoraleRow(TraitProfile traits, int leadership)
    {
        int charm = _hero!.GetSkillValue(DefaultSkills.Charm);

        string value = Texts.MoraleGainValue(HeroBoostStats.MoraleGain(leadership, charm, traits).ToString()).ToString();

        List<string> lines = [Texts.MoraleHint(charm.ToString()).ToString()];
        float mercyFraction = TraitInfluence.SignedFraction(traits.Mercy, ModSettings.TraitInfluenceStrength);
        if (mercyFraction != 0f)
            lines.Add(TraitLine(TraitKind.Mercy, traits.Mercy, FormatSignedPercent(mercyFraction)));

        AddRow(BoostType.MoraleBoost.GetDisplayName(), value, lines);
    }

    private void AddHealthRegenRow(TraitProfile traits, int leadership)
    {
        int medicine = _hero!.GetSkillValue(DefaultSkills.Medicine);
        List<TraitContribution> breakdown = [];
        float amount = HeroBoostStats.HealPerTick(leadership, medicine, traits, breakdown);
        string interval = HeroBoostStats.HealInterval(traits).ToString(OneDecimalFormat);

        string value = Texts.HealValue(amount.ToString(OneDecimalFormat), interval).ToString();

        List<string> lines = [Texts.HealHint(medicine.ToString(), interval).ToString()];
        for (int i = 0; i < breakdown.Count; i++)
            lines.Add(TraitLine(breakdown[i]));

        AddRow(BoostType.HealthRegenerationBoost.GetDisplayName(), value, lines);
    }

    private void AddRow(string definition, string value, List<string> hintLines)
    {
        string hint = string.Join(HintLineSeparator, hintLines);
        BattleBoostsInfo.Add(new StringPairItemVM(definition, value, new BasicTooltipViewModel(() => hint)));
    }

    private static string TraitLine(TraitContribution c) => TraitLine(c.Kind, c.Level, FormatSignedPercent(c.Fraction));

    private static string TraitLine(TraitKind kind, int level, string effect) => Texts.TraitLine(TraitName(kind), FormatSigned(level), effect).ToString();

    private static TextObject TraitName(TraitKind kind) => kind switch
    {
        TraitKind.Valor       => DefaultTraits.Valor.Name,
        TraitKind.Calculating => DefaultTraits.Calculating.Name,
        TraitKind.Honor       => DefaultTraits.Honor.Name,
        TraitKind.Generosity  => DefaultTraits.Generosity.Name,
        _                     => DefaultTraits.Mercy.Name,
    };

    private static string FormatSigned(int value) => value.ToString(SignedFormat);

    private static string FormatSignedPercent(float fraction) => (fraction * PercentScale).ToString(SignedOneDecimalFormat) + "%";

    private static string FormatSeconds(float seconds) => Texts.Seconds(seconds.ToString(OneDecimalFormat)).ToString();
}