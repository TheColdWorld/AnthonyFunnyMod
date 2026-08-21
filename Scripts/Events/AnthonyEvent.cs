using AnthonyFunnyMod.Scripts.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Events;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Utils;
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
        },ModOptionKey("LARGER","ANTHONY_FUNNY_MOD_RELIC_MINI_DOORMAKER"),HoverTipFactory.FromRelic<MiniDoormaker>()),
       new(this,async ()=>{
            await RelicCmd.Obtain<MerchantController>(Owner!);
            SetEventFinished(L10NLookup($"{Id.Entry}.end.REWARD.description"));
        },ModOptionKey("LARGER","ANTHONY_FUNNY_MOD_RELIC_MERCHANT_CONTROLLER"),HoverTipFactory.FromRelic<MerchantController>()),
        ];
    private WeightedList<EventOption> Pool_Larger_GetSmaller => new()
    {
        {new EventOption(this,() => RelicCmd.Obtain<AnthonyKiller>(Owner!.RunState.Players[0]),ModOptionKey("LARGER","GET_SMALLER")).ThatWillKillPlayerIf(p=>true) ,90},
        { new(this,async ()=>{await RelicCmd.Obtain<TimeEaterWatch>(Owner!);SetEventFinished(L10NLookup($"{Id.Entry}.end.REWARD.description")); },ModOptionKey("LARGER","GET_SMALLER_TIME_EATER"),HoverTipFactory.FromRelic<TimeEaterWatch>()),5},
        { new(this,async ()=>{await RelicCmd.Obtain<AnthonyForbiddenGrimoire>(Owner!);SetEventFinished(L10NLookup($"{Id.Entry}.end.REWARD.description")); },ModOptionKey("LARGER","GET_SMALLER_FORBIDDEN_GRIMOIRE"),HoverTipFactory.FromRelic<AnthonyForbiddenGrimoire>()),4},
        { new(this,async ()=>{await RelicCmd.Obtain<TimeEaterWatchPlus>(Owner!);SetEventFinished(L10NLookup($"{Id.Entry}.end.REWARD.description")); },ModOptionKey("LARGER","GET_SMALLER_TIME_EATER_PLUS"),HoverTipFactory.FromRelic<TimeEaterWatchPlus>()),1},
    };
    protected override IReadOnlyList<EventOption> GenerateInitialOptions() => [new(this, Next, InitialOptionKey("NEXT"))];
    private async Task Next()
    {
        if (Owner is null)
        {
            SetEventState(L10NLookup($"{Id.Entry}.pages.FALLBACK.description"), [new(this, async () => SetEventFinished(L10NLookup($"{Id.Entry}.end.RUN.description")), ModOptionKey("FALLBACK", "RUN"))]);
        }
        else if (Owner.Deck.Cards.Count >= DynamicVars.Cards.IntValue)
        {
            List<EventOption> options = [];
            EventOption? relic = Rng.NextItem(Pool_Larger_Relic);
            if (relic is not null) options.Add(relic);
            options.Add(new(this, async () =>
            {
                await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner, false);
                SetEventFinished(L10NLookup($"{Id.Entry}.end.REWARD.description"));
            }, ModOptionKey("LARGER", "GOLD")));
            EventOption? smaller = Pool_Larger_GetSmaller.GetRandom(Rng);
            if (smaller is not null) options.Add(smaller);
            options.Add(new(this, async () => SetEventFinished(L10NLookup($"{Id.Entry}.end.REFUSE.description")), ModOptionKey("LARGER", "REFUSE")));
            SetEventState(L10NLookup($"{Id.Entry}.pages.LARGER.description"), options);
        }
        else
        {
            EventOption cardAdder = new(this, async () =>
            {
                await RelicCmd.Obtain<AnthonyCardAdderRelic>(Owner);
                SetEventFinished(L10NLookup($"{Id.Entry}.end.ANTHONY_FUNNY_MOD_RELIC_ANTHONY_CARD_ADDER_RELIC.description"));
            }, ModOptionKey("SMALLER", "ANTHONY_FUNNY_MOD_RELIC_ANTHONY_CARD_ADDER_RELIC"), HoverTipFactory.FromRelic<AnthonyCardAdderRelic>());
            EventOption refuse = new EventOption(this, () => RelicCmd.Obtain<AnthonyKiller>(Owner.RunState.Players[0]),ModOptionKey("SMALLER","REFUSE")).ThatWillKillPlayerIf(p=> true);
            if(Owner.RunState.CurrentActIndex ==1)
            {
                EventOption threeThinkings = new(this, async () =>
                {
                    await RelicCmd.Obtain<AnthonyThreeThinkings>(Owner);
                    SetEventFinished(L10NLookup($"{Id.Entry}.end.ANTHONY_FUNNY_MOD_RELIC_ANTHONY_THREE_THINKINGS.description"));
                }, ModOptionKey("SMALLER", "ANTHONY_FUNNY_MOD_RELIC_ANTHONY_THREE_THINKINGS"), HoverTipFactory.FromRelic<AnthonyThreeThinkings>());
                SetEventState(L10NLookup($"{Id.Entry}.pages.SMALLER.description"), [cardAdder, threeThinkings, refuse]);
            }
            else
            {
                SetEventState(L10NLookup($"{Id.Entry}.pages.SMALLER.description"), [cardAdder,refuse]);
            }
            
        }
    }


    protected override Task BeforeEventStarted(bool isPreFinished)
    {
        Owner?.CanUseOrRemovePotions = false;   
        return Task.CompletedTask;
    }
    protected override void OnEventFinished() => Owner?.CanUseOrRemovePotions = true;
}
