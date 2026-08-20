using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Relics;

[RegisterRelic(typeof(EventRelicPool))]
public class AnthonyCardAdderRelic : ModRelicTemplate // ANTHONY_FUNNY_MOD_RELIC_ANTHONY_CARD_ADDER_RELIC
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("MinRelicCount",40),
        new DynamicVar("Executing",0),
        ];
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override RelicAssetProfile AssetProfile => new(
        IconPath: "res://images/ui/game_over_screen/badge_big_deck.png",
        IconOutlinePath: "res://images/ui/game_over_screen/badge_big_deck.png",
        BigIconPath: "res://images/ui/game_over_screen/badge_big_deck.png"
    );
    public override async Task AfterObtained()
    {
        Owner.Deck.CardAddFinished += OnDeckChanged;
        Owner.Deck.CardRemoveFinished += OnDeckChanged;
        await OnExecute();
    }
    public override async Task AfterRemoved()
    {
        Owner.Deck.CardAddFinished -= OnDeckChanged;
        Owner.Deck.CardRemoveFinished -= OnDeckChanged;
    }
    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        Owner.Deck.CardAddFinished -= OnDeckChanged;
        Owner.Deck.CardRemoveFinished -= OnDeckChanged;
        Owner.Deck.CardAddFinished += OnDeckChanged;
        Owner.Deck.CardRemoveFinished += OnDeckChanged;
    }
    private void OnDeckChanged()
    {
        TaskHelper.RunSafely(OnExecute());
    }
    private async Task OnExecute()
    {
        if (!Owner.Relics.Contains(this)) return;
        if (DynamicVars["Executing"].IntValue != 0) return;
        DynamicVars["Executing"].BaseValue = 1;
        Flash();
        while (Owner.Deck.Cards.Count < DynamicVars["MinRelicCount"].IntValue)
        {
            await RewardsCmd.OfferCustom(Owner, [new CardReward(new([Owner.Character.CardPool], CardCreationSource.Other, CardRarityOddsType.RegularEncounter), 4, Owner)]);
        }
        DynamicVars["Executing"].BaseValue = 0;
    }

}
