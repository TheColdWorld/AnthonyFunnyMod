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
public class AnthonyForbiddenGrimoireB : ModCardTemplate
{
    public const CardType CardType = CardType.Power;
    public const CardRarity CardRarity = CardRarity.Ancient;
    public const TargetType CardTargetType = TargetType.Self;
    private const bool CardShouldShowInCardLibrary = true;
    public AnthonyForbiddenGrimoireB() : base(0, CardType, CardRarity, CardTargetType, CardShouldShowInCardLibrary) { }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!IsInCombat) return;
        if (Owner.Deck.Cards.Count < DynamicVars.Cards.IntValue)
        {
            Killed = true;
            await CreaturesUtils.KillAllAsync();
        }
        else
        {
            for (int i = 0; i < ResolveEnergyXValue(); i++)
            {
                await Task.Delay(500);
                await CreatureCmd.TriggerAnim(base.Owner.Creature, "PowerUp", base.Owner.Character.PowerUpAnimDelay);
                await PowerCmd.Apply<ForbiddenGrimoirePower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
            }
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
            if (DeckVersion is AnthonyForbiddenGrimoireB card) card.Killed = value;
        }
    }
    protected override bool HasEnergyCostX => true;
    public override CardAssetProfile AssetProfile => new("res://images/packed/card_portraits/necrobinder/forbidden_grimoire.png", "res://images/packed/card_portraits/necrobinder/beta/forbidden_grimoire.png");
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Eternal];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(40)];
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(-10);
}
