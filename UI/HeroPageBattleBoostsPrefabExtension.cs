using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.Prefabs2;

namespace BattleBoosts.UI;

// BB-FEATURE: "Battle Boosts" section on the hero encyclopedia page | gate: setting:EnableThisModification (visibility bound to the mixin)
[PrefabExtension("EncyclopediaHeroPage", "descendant::Widget[@Id='InfoContainer']")]
public class HeroPageBattleBoostsPrefabExtension : PrefabExtensionInsertPatch
{
    public override InsertType Type => InsertType.Append;

    [PrefabExtensionFileName(true)]
    public string File => "HeroPageBattleBoostsPatch";
}