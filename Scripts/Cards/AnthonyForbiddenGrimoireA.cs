using AnthonyFunnyMod.Scripts.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace AnthonyFunnyMod.Scripts.Cards;

[RegisterCard(typeof(EventCardPool))]
public class AnthonyForbiddenGrimoireA : ModCardTemplate
{
    public const CardType CardType = CardType.Power;
    public const CardRarity CardRarity = CardRarity.Ancient;
    public const TargetType CardTargetType = TargetType.Self;
    private const bool CardShouldShowInCardLibrary = true;
    public AnthonyForbiddenGrimoireA() : base(0, CardType, CardRarity, CardTargetType, CardShouldShowInCardLibrary) { }
    public override async Task BeforeCombatStartLate()
    {
        if (IsMutable && DeckVersion is AnthonyForbiddenGrimoireA card)
        {
            _removedCards = card.RemovedCards;
        }
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!IsInCombat) return;
        for (int i = 0; i < ResolveEnergyXValue(); i++)
        {
            if (RemovedCards > DynamicVars.Cards.IntValue)
            {
                Killed = true;
                await CreaturesUtils.KillAllAsync();
            }
            else
            {
                await Task.Delay(200);
                await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
                await PowerCmd.Apply<ForbiddenGrimoirePower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
                RemovedCards++;
            }
        }

    }
    private int _removedCards = 0;
    [SavedProperty]
    public int RemovedCards
    {
        get => _removedCards;
        set
        {
            AssertMutable();
            _removedCards = value;
            if (DeckVersion is AnthonyForbiddenGrimoireA card && card.IsMutable) card.RemovedCards = value;
        }
    }
    private bool _killed = false;
    [SavedProperty]
    public bool Killed
    {
        get => _killed;
        set
        {
            AssertMutable();
            _killed = value;
            if (DeckVersion is AnthonyForbiddenGrimoireA card) card.Killed = value;
        }
    }
    protected override bool HasEnergyCostX => true;
    public override CardAssetProfile AssetProfile => new("res://images/packed/card_portraits/necrobinder/forbidden_grimoire.png", "res://images/packed/card_portraits/necrobinder/beta/forbidden_grimoire.png");
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Eternal];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(10)];
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(-10);
}
