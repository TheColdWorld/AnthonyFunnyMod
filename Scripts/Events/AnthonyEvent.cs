using AnthonyFunnyMod.Scripts.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Events;

[RegisterSharedEvent]
public class AnthonyEvent : ModEventTemplate // ANTHONY_FUNNY_MOD_EVENT_ANTHONY_EVENT
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(40), new GoldVar(400)];
    public override EventAssetProfile AssetProfile => new(InitialPortraitPath: "res://AnthonyFunnyMod/images/scenes/AnthonyAncient_Background.png");
    private IReadOnlyList<EventOption> Pool_Larger_Relic => [
        new(this,async ()=>{
            await RelicCmd.Obtain<AnthonyTreasure>(Owner!);
            SetEventFinished(L10NLookup($"{Id.Entry}.end.REWARD.description"));
        },ModOptionKey("LARGER","ANTHONY_FUNNY_MOD_RELIC_ANTHONY_TREASURE"),HoverTipFactory.FromRelic<AnthonyTreasure>()),
        new(this,async ()=>{
            await RelicCmd.Obtain<MiniDoormaker>(Owner!);
            SetEventFinished(L10NLookup($"{Id.Entry}.end.REWARD.description"));
        },ModOptionKey("LARGER","ANTHONY_FUNNY_MOD_RELIC_MINI_DOORMAKER"),HoverTipFactory.FromRelic<MiniDoormaker>())
        ];
    protected override IReadOnlyList<EventOption> GenerateInitialOptions() => [new(this, Next, InitialOptionKey("NEXT"))];
    private async Task Next()
    {
        if (Owner is null)
        {
            SetEventState(L10NLookup($"{Id.Entry}.pages.FALLBACK.description"), [new(this, async () => SetEventFinished(L10NLookup($"{Id.Entry}.end.RUN.description")), ModOptionKey("FALLBACK", "RUN"))]);
        }
        else if (Owner.Deck.Cards.Count >= DynamicVars.Cards.IntValue)
        {
            EventOption? relic = Rng.NextItem(Pool_Larger_Relic);
            EventOption gold = new(this, async () =>
            {
                await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner, false);
                SetEventFinished(L10NLookup($"{Id.Entry}.end.REWARD.description"));
            }, ModOptionKey("LARGER", "GOLD"));
            EventOption refuse = new(this, async () => SetEventFinished(L10NLookup($"{Id.Entry}.end.REFUSE.description")), ModOptionKey("LARGER", "REFUSE"));
            if (relic == null)
            {
                SetEventState(L10NLookup($"{Id.Entry}.pages.LARGER.description"), [gold, refuse]);
            }
            else
            {
                SetEventState(L10NLookup($"{Id.Entry}.pages.LARGER.description"), [relic, gold, refuse]);
            }
        }
        else
        {
            SetEventState(L10NLookup($"{Id.Entry}.pages.SMALLER.description"), [new(this, async () => {
                await RelicCmd.Obtain<AnthonyCardAdderRelic>(Owner);
                SetEventFinished(L10NLookup($"{Id.Entry}.end.SMALL.description"));
            },ModOptionKey("SMALLER","GET"),HoverTipFactory.FromRelic<AnthonyCardAdderRelic>())]);
        }
    }


    protected override Task BeforeEventStarted(bool isPreFinished)
    {
        Owner?.CanUseOrRemovePotions = false;
        return Task.CompletedTask;
    }
    protected override void OnEventFinished() => Owner?.CanUseOrRemovePotions = true;
}
