using AnthonyFunnyMod.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Cards;

[RegisterCard(typeof(ColorlessCardPool))]
public class AnthonyDefendCard : ModCardTemplate //ANTHONY_FUNNY_MOD_CARD_ANTHONY_DEFEND_CARD
{
    private const int baseEnergyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const bool shouldShowInCardLibrary = true;
    private const TargetType targetType = TargetType.Self;
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(10,ValueProp.Move),
        new BlockVar("BlockNextTurn", 5m, ValueProp.Move),
        new ("MaxBlock",15)
    ];
    public override bool GainsBlock => true;
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://AnthonyFunnyMod/images/cards/{nameof(AnthonyDefendCard)}.png"
    );
    public AnthonyDefendCard() : base(baseEnergyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {

    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal blockGain = base.DynamicVars.Block.BaseValue;
        await CreatureCmd.GainBlock(base.Owner.Creature, blockGain, base.DynamicVars.Block.Props, cardPlay);
        await PowerCmd.Apply<NoMoreBlockPower>(choiceContext, Owner.Creature, DynamicVars["MaxBlock"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<BlockNextTurnPower>(choiceContext, Owner.Creature, DynamicVars["BlockNextTurn"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(5m);
        DynamicVars["BlockNextTurn"].UpgradeValueBy(3m);
        DynamicVars["MaxBlock"].UpgradeValueBy(5m);
    }
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
}
