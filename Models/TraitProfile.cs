using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.MountAndBlade;

namespace BattleBoosts.Models
{
    // Snapshot of a leader's personality traits, read once and cached on their LeaderState.
    // Resolves to Neutral (all zeros) for non-heroes and in Custom Battle, where no Campaign exists.
    internal readonly record struct TraitProfile(int Valor, int Calculating, int Honor, int Generosity, int Mercy)
    {
        public static readonly TraitProfile Neutral = new(0, 0, 0, 0, 0);

        public static TraitProfile Create(Agent leader) =>
            Campaign.Current == null || leader.Character is not CharacterObject character ? Neutral : FromCharacter(character);

        public static TraitProfile Create(Hero hero) =>
            hero.CharacterObject is CharacterObject character ? FromCharacter(character) : Neutral;

        private static TraitProfile FromCharacter(CharacterObject character) => new(
            character.GetTraitLevel(DefaultTraits.Valor),
            character.GetTraitLevel(DefaultTraits.Calculating),
            character.GetTraitLevel(DefaultTraits.Honor),
            character.GetTraitLevel(DefaultTraits.Generosity),
            character.GetTraitLevel(DefaultTraits.Mercy));
    }
}