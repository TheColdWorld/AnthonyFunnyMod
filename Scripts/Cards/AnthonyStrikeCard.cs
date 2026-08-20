using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Cards;

[RegisterCard(typeof(ColorlessCardPool))]
public class AnthonyStrikeCard : ModCardTemplate//ANTHONY_FUNNY_MOD_CARD_ANTHONY_STRIKE_CARD
{
    public const int Cost = 1;
    public const CardType CardType = CardType.Attack;
    public const CardRarity CardRarity = CardRarity.Uncommon;
    public const TargetType CardTargetType = TargetType.AnyEnemy;
    private const bool CardShouldShowInCardLibrary = true;
    public AnthonyStrikeCard() : base(Cost, CardType, CardRarity, CardTargetType, CardShouldShowInCardLibrary) { }
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(5m),
        new ExtraDamageVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => card.Owner.PlayerCombatState is null?0:card.Owner.PlayerCombatState.AllCards.Count(c=>c is AnthonyStrikeCard))
    ];
    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(1);
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
    }
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://AnthonyFunnyMod/images/cards/{nameof(AnthonyStrikeCard)}.png"
    );
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.CalculatedDamage)
            .FromCard(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(CreateClone(), PileType.Draw, Owner, CardPilePosition.Random));
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(Owner.RunState.CloneCard(this), Owner.Deck, CardPilePosition.Bottom, this, false));
    }
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Eternal];
}
