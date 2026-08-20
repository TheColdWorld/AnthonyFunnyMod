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
public class PerfectAnthonyStrikeCard : ModCardTemplate // ID:ANTHONY_FUNNY_MOD_CARD_PERFECT_ANTHONY_STRIKE_CARD
{
    private const int baseEnergyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Ancient;
    private const bool shouldShowInCardLibrary = true;
    private const TargetType targetType = TargetType.AnyEnemy;
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(1m),
        new ExtraDamageVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((CardModel card, Creature? _) => card.Owner.PlayerCombatState is null?0:card.Owner.PlayerCombatState.AllCards.Count(c=>c.DeckVersion!= null))
    ];
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://AnthonyFunnyMod/images/cards/{nameof(PerfectAnthonyStrikeCard)}.png"
    );
    public PerfectAnthonyStrikeCard() : base(baseEnergyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3m);
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    public override Boolean CanBeGeneratedInCombat => true;
    public override Boolean CanBeGeneratedByModifiers => true;

}
