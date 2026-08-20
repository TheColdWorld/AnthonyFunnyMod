using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Relics;

[RegisterRelic(typeof(EventRelicPool))]
public class TimeEaterWatchPlus : ModRelicTemplate // ANTHONY_FUNNY_MOD_RELIC_TIME_EATER_WATCH_PLUS
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override RelicAssetProfile AssetProfile => new(
        "res://images/relics/pocketwatch.png",
        "res://images/atlases/relic_outline_atlas.sprites/pocketwatch.tres",
        "res://images/relics/pocketwatch.png"
        );
    public override Boolean HasUponPickupEffect => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(6)];
    public int PlayedCards
    {
        get => _playedCards;
        set
        {
            AssertMutable();
            _playedCards = value;
            InvokeDisplayAmountChanged();
        }
    }
    private int _playedCards = 0;
    private bool _inCombat = false;
    public override bool ShowCounter => _inCombat;
    public override int DisplayAmount => PlayedCards;
    public override async Task BeforeCombatStart()
    {
        _inCombat = true;
        if (IsMutable) PlayedCards = 0;
    }
    public override async Task AfterCombatEnd(CombatRoom room)
    {
        _inCombat = false;
        InvokeDisplayAmountChanged();
    }
    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!IsMutable) return;
        PlayedCards++;
        if (PlayedCards == DynamicVars.Cards.IntValue)
        {
            Flash();
            PlayerCmd.EndTurn(Owner, false);
            PlayedCards = 0;
        }
    }
    public override async Task AfterObtained()
    {
        foreach (CardModel item in await CardSelectCmd.FromDeckGeneric(Owner, new(SelectionScreenPrompt, 0, int.MaxValue)))
        {
            await CardPileCmd.RemoveFromDeck(item);
        }
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Eternal)];
}
