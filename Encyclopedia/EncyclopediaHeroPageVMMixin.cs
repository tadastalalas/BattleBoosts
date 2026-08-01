using System.Collections.Generic;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using BattleBoosts.Boosts;
using BattleBoosts.Enums;
using BattleBoosts.Handlers;
using BattleBoosts.Models;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ViewModelCollection.Encyclopedia.Pages;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using MathF = TaleWorlds.Library.MathF;

namespace BattleBoosts.Encyclopedia
{
    [ViewModelMixin(nameof(EncyclopediaHeroPageVM.RefreshValues), true)]
    public class EncyclopediaHeroPageVMMixin : BaseViewModelMixin<EncyclopediaHeroPageVM>
    {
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
            BattleBoostsText = new TextObject("{=BB_001}Battle Boosts").ToString();
            BattleBoostsInfo.Clear();
            IsBattleBoostsVisible = false;

            if (_hero == null || MCMSettings.Instance is not MCMSettings settings || !settings.EnableThisModification)
                return;

            IsBattleBoostsVisible = true;

            TraitProfile traits = TraitProfile.Create(_hero);
            int strength = settings.TraitInfluenceStrength;
            int leadership = _hero.GetSkillValue(DefaultSkills.Leadership);
            float leadershipFactor = HeroBoostStats.LeadershipFactor(leadership, settings);

            AddStartingBoostsRow(settings, traits, leadership, strength);
            AddMaxUsesRow(settings, traits, leadership, strength);
            AddTroopsAffectedRow(settings, leadership, leadershipFactor);
            AddDurationRow(settings, traits, strength);
            AddCooldownRow(settings, traits, strength);

            AddSkillDependentRow(BoostType.AttackDamageBoost, settings, traits, leadershipFactor);
            AddSkillDependentRow(BoostType.AttackSpeedBoost, settings, traits, leadershipFactor);
            AddSkillDependentRow(BoostType.DefenceBoost, settings, traits, leadershipFactor);
            AddSkillDependentRow(BoostType.MovementSpeedBoost, settings, traits, leadershipFactor);
            AddMoraleRow(settings, traits, leadership);
            AddHealthRegenRow(settings, traits, leadership);
        }

        private void AddStartingBoostsRow(MCMSettings settings, TraitProfile traits, int leadership, int strength)
        {
            int maxUses = HeroBoostStats.MaxUsesPerType(leadership, traits, settings);
            int ageBase = LeaderHandler.ResolveStartingBoostCount(_hero!.Age);
            int genBonus = TraitInfluence.BonusCount(traits.Generosity, strength);
            int total = HeroBoostStats.StartingBoosts(_hero, traits, settings, maxUses);

            List<string> lines = [new TextObject("{=BB_148}Boost uses granted when a battle starts, based on age and Generosity.").ToString()];
            TextObject ageLine = new("{=BB_149}Age {AGE}: {BASE}");
            ageLine.SetTextVariable("AGE", ((int)_hero.Age).ToString());
            ageLine.SetTextVariable("BASE", ageBase.ToString());
            lines.Add(ageLine.ToString());
            if (genBonus != 0)
                lines.Add(TraitLine(TraitKind.Generosity, traits.Generosity, FormatSigned(genBonus)));

            AddRow(new TextObject("{=BB_138}Starting Boosts").ToString(), total.ToString(), lines);
        }

        private void AddMaxUsesRow(MCMSettings settings, TraitProfile traits, int leadership, int strength)
        {
            int baseUses = MathF.Min(LeaderHandler.ResolveMaxUsesForSkill(leadership), settings.MaxUsesPerBoostType);
            int genBonus = TraitInfluence.BonusCount(traits.Generosity, strength);
            int total = HeroBoostStats.MaxUsesPerType(leadership, traits, settings);

            List<string> lines = [new TextObject("{=BB_151}Most uses of a single boost type this hero can hold in one battle.").ToString()];
            TextObject skillLine = new("{=BB_152}Leadership {VALUE}: {BASE}");
            skillLine.SetTextVariable("VALUE", leadership.ToString());
            skillLine.SetTextVariable("BASE", baseUses.ToString());
            lines.Add(skillLine.ToString());
            if (genBonus != 0)
                lines.Add(TraitLine(TraitKind.Generosity, traits.Generosity, FormatSigned(genBonus)));

            AddRow(new TextObject("{=BB_139}Max Uses per Boost").ToString(), total.ToString(), lines);
        }

        private void AddTroopsAffectedRow(MCMSettings settings, int leadership, float leadershipFactor)
        {
            TextObject value = new("{=BB_146}{PCT}%");
            value.SetTextVariable("PCT", ((int)MathF.Round(leadershipFactor * 100f)).ToString());
            TextObject hint = new("{=BB_153}Share of followers that receive this hero's boosts, based on Leadership ({VALUE}/{MAX}).");
            hint.SetTextVariable("VALUE", leadership.ToString());
            hint.SetTextVariable("MAX", settings.SkillLevelForMaximumBoost.ToString());
            AddRow(new TextObject("{=BB_140}Troops Affected").ToString(), value.ToString(), [hint.ToString()]);
        }

        private void AddDurationRow(MCMSettings settings, TraitProfile traits, int strength)
        {
            List<string> lines = [BaseSecondsLine("{=BB_154}How long this hero's boosts last. Base: {BASE}s.", settings.BoostDuration)];
            float calcFraction = TraitInfluence.SignedFraction(traits.Calculating, strength);
            if (calcFraction != 0f)
                lines.Add(TraitLine(TraitKind.Calculating, traits.Calculating, FormatSignedPercent(calcFraction)));

            AddRow(new TextObject("{=BB_141}Boost Duration").ToString(), FormatSeconds(HeroBoostStats.Duration(traits, settings)), lines);
        }

        private void AddCooldownRow(MCMSettings settings, TraitProfile traits, int strength)
        {
            List<string> lines = [BaseSecondsLine("{=BB_155}Time before the same boost type is ready again. Base: {BASE}s.", settings.BoostCooldown)];
            float honorFraction = TraitInfluence.SignedFraction(traits.Honor, strength);
            if (honorFraction != 0f)
                lines.Add(TraitLine(TraitKind.Honor, traits.Honor, FormatSignedPercent(-honorFraction)));

            AddRow(new TextObject("{=BB_142}Boost Cooldown").ToString(), FormatSeconds(HeroBoostStats.Cooldown(traits, settings)), lines);
        }

        private void AddSkillDependentRow(BoostType boostType, MCMSettings settings, TraitProfile traits, float leadershipFactor)
        {
            List<TraitContribution> breakdown = [];
            float effectiveMaxBonus = HeroBoostStats.EffectiveMaxBonus(boostType, traits, settings, breakdown);
            int minPct = (int)MathF.Round(HeroBoostStats.BonusFraction(effectiveMaxBonus, leadershipFactor, 0f) * 100f);
            int maxPct = (int)MathF.Round(HeroBoostStats.BonusFraction(effectiveMaxBonus, leadershipFactor, 1f) * 100f);

            TextObject value = new("{=BB_143}+{MIN}% – +{MAX}%");
            value.SetTextVariable("MIN", minPct.ToString());
            value.SetTextVariable("MAX", maxPct.ToString());

                        TextObject intro = new("{=BB_156}Effect on troops, from untrained (troop skill 0) to elite (troop skill {MAXSKILL}). Leadership weighs 30%, the troop's own skill 70%.");
            intro.SetTextVariable("MAXSKILL", settings.SkillLevelForMaximumBoost.ToString());
            List<string> lines = [intro.ToString()];
            if (breakdown.Count == 0)
                lines.Add(new TextObject("{=BB_157}No trait influence.").ToString());
            for (int i = 0; i < breakdown.Count; i++)
                lines.Add(TraitLine(breakdown[i]));

            AddRow(boostType.GetDisplayName(), value.ToString(), lines);
        }

        private void AddMoraleRow(MCMSettings settings, TraitProfile traits, int leadership)
        {
            int charm = _hero!.GetSkillValue(DefaultSkills.Charm);

            TextObject value = new("{=BB_144}+{GAIN} morale");
            value.SetTextVariable("GAIN", HeroBoostStats.MoraleGain(leadership, charm, traits, settings).ToString());

            TextObject intro = new("{=BB_158}Exact value — based on this hero's Leadership and Charm ({CHARM}).");
            intro.SetTextVariable("CHARM", charm.ToString());
            List<string> lines = [intro.ToString()];
            float mercyFraction = TraitInfluence.SignedFraction(traits.Mercy, settings.TraitInfluenceStrength);
            if (mercyFraction != 0f)
                lines.Add(TraitLine(TraitKind.Mercy, traits.Mercy, FormatSignedPercent(mercyFraction)));

            AddRow(BoostType.MoraleBoost.GetDisplayName(), value.ToString(), lines);
        }

        private void AddHealthRegenRow(MCMSettings settings, TraitProfile traits, int leadership)
        {
            int medicine = _hero!.GetSkillValue(DefaultSkills.Medicine);
            List<TraitContribution> breakdown = [];
            float amount = HeroBoostStats.HealPerTick(leadership, medicine, traits, settings, breakdown);
            string interval = HeroBoostStats.HealInterval(settings).ToString("0.#");

            TextObject value = new("{=BB_145}+{AMOUNT} HP / {INTERVAL}s");
            value.SetTextVariable("AMOUNT", amount.ToString("0.#"));
            value.SetTextVariable("INTERVAL", interval);

            TextObject intro = new("{=BB_159}Exact value — based on this hero's Leadership and Medicine ({MEDICINE}). Heals every {INTERVAL}s while the boost is active.");
            intro.SetTextVariable("MEDICINE", medicine.ToString());
            intro.SetTextVariable("INTERVAL", interval);
            List<string> lines = [intro.ToString()];
            for (int i = 0; i < breakdown.Count; i++)
                lines.Add(TraitLine(breakdown[i]));

            AddRow(BoostType.HealthRegenerationBoost.GetDisplayName(), value.ToString(), lines);
        }

        private void AddRow(string definition, string value, List<string> hintLines)
        {
            string hint = string.Join("\n", hintLines);
            BattleBoostsInfo.Add(new StringPairItemVM(definition, value, new BasicTooltipViewModel(() => hint)));
        }

        private static string TraitLine(TraitContribution c) => TraitLine(c.Kind, c.Level, FormatSignedPercent(c.Fraction));

        private static string TraitLine(TraitKind kind, int level, string effect)
        {
            TextObject line = new("{=BB_150}{TRAIT} {LEVEL}: {EFFECT}");
            line.SetTextVariable("TRAIT", TraitName(kind));
            line.SetTextVariable("LEVEL", FormatSigned(level));
            line.SetTextVariable("EFFECT", effect);
            return line.ToString();
        }

        private static TextObject TraitName(TraitKind kind) => kind switch
        {
            TraitKind.Valor       => DefaultTraits.Valor.Name,
            TraitKind.Calculating => DefaultTraits.Calculating.Name,
            TraitKind.Honor       => DefaultTraits.Honor.Name,
            TraitKind.Generosity  => DefaultTraits.Generosity.Name,
            _                     => DefaultTraits.Mercy.Name,
        };

        private static string FormatSigned(int value) => value.ToString("+0;-0");

        private static string FormatSignedPercent(float fraction) => (fraction * 100f).ToString("+0.#;-0.#") + "%";

        private static string FormatSeconds(float seconds)
        {
            TextObject text = new("{=BB_147}{SECONDS}s");
            text.SetTextVariable("SECONDS", seconds.ToString("0.#"));
            return text.ToString();
        }

        private static string BaseSecondsLine(string template, float baseSeconds)
        {
            TextObject text = new(template);
            text.SetTextVariable("BASE", baseSeconds.ToString("0.#"));
            return text.ToString();
        }
    }
}