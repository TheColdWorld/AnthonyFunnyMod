using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Cards;

[RegisterCard(typeof(EventCardPool))]
public class PerfectAnthonyDefendCard : ModCardTemplate //ID: ANTHONY_FUNNY_MOD_CARD_PERFECT_ANTHONY_DEFEND_CARD
{
    private const int baseEnergyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Ancient;
    private const bool shouldShowInCardLibrary = true;
    private const TargetType targetType = TargetType.Self;
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(1m),
        new CalculationExtraVar(1m),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((CardModel card, Creature? _) => card.Owner.PlayerCombatState is null?0:card.Owner.PlayerCombatState.AllCards.Count(c=>c.DeckVersion!= null))
    ];
    public override bool GainsBlock => true;
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://AnthonyFunnyMod/images/cards/{nameof(PerfectAnthonyDefendCard)}.png"
    );
    public PerfectAnthonyDefendCard() : base(baseEnergyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {

    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal blockGain = base.DynamicVars.CalculatedBlock.Calculate(cardPlay.Target);
        await CreatureCmd.GainBlock(Owner.Creature, blockGain, base.DynamicVars.CalculatedBlock.Props, cardPlay);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3m);
        DynamicVars.CalculationExtra.UpgradeValueBy(1m);
    }
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
}
