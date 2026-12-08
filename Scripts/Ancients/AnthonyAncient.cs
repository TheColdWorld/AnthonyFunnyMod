using AnthonyFunnyMod.Scripts.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Utils;
using System.Collections.Generic;

namespace AnthonyFunnyMod.Scripts.Ancients;

[RegisterSharedAncient]
public class AnthonyAncient : ModAncientEventTemplate //ANTHONY_FUNNY_MOD_EVENT_ANTHONY_ANCIENT
{
    public AnthonyAncient() : base() => ALL = [.. Pool_Larger, .. Pool_Miner, .. Pool_TimeEater, .. Pool_Others_Act2];
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new("min_card_count",40)
        ];
    public override EventAssetProfile AssetProfile => new(BackgroundScenePath: "res://AnthonyFunnyMod/scenes/AnthonyAncient.tscn");
    public IReadOnlyList<EventOption> ALL;
    public override IEnumerable<EventOption> AllPossibleOptions => ALL;
    private IReadOnlyList<EventOption> Pool_Others_Act2 => [CreateModRelicOption<MerchantController>(), CreateModRelicOption<AnthonyForbiddenGrimoire>(), CreateModRelicOption<AnthonyThreeThinkings>(),];
    private IReadOnlyList<EventOption> Pool_Others_Act3P => [CreateModRelicOption<MerchantController>(), CreateModRelicOption<AnthonyForbiddenGrimoire>()];
    private IReadOnlyList<EventOption> Pool_Others
    {
        get
        {
            if (Owner is null || Owner.RunState is null) return [];
            return Owner.RunState.Act.Index == 1
                ? Pool_Others_Act2
                : Pool_Others_Act3P;
        }
    }
    private WeightedList<EventOption> Pool_TimeEater => new()
    {
        { CreateModRelicOption<TimeEaterWatch>(),9},
        { CreateModRelicOption<TimeEaterWatchPlus>(),1}
    };
    private IReadOnlyList<EventOption> Pool_Larger => [
            CreateModRelicOption<AnthonyTreasure>(),
            CreateModRelicOption<MiniDoormaker>(),
        ];
    private IReadOnlyList<EventOption> Pool_Miner => [
        CreateModRelicOption<AnthonyCardAdderRelic>()
        ];
    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        if (Owner == null) return ALL;
        List<EventOption> options = new(3);
        if (Owner.Deck.Cards.Count >= DynamicVars["min_card_count"].IntValue)
        {
            var item1 = Pool_TimeEater.GetRandom(Rng);
            if (item1 is not null) options.Add(item1);
            var item2 = Rng.NextItem(Pool_Larger);
            if (item2 is not null) options.Add(item2);
        }
        else
        {
            var item2 = Rng.NextItem(Pool_Miner);
            if (item2 is not null) options.Add(item2);
        }
        var item3 = Rng.NextItem(Pool_Others);
        if (item3 is not null) options.Add(item3);
        return options;
    }
    public override bool IsValidForAct(ActModel act) => act.Index > 0;
    public override AncientEventPresentationAssetProfile AncientPresentationAssetProfile => new(
        "res://AnthonyFunnyMod/images/AnthonyIcon.png",
        "res://AnthonyFunnyMod/images/AnthonyIcon.png",
        "res://AnthonyFunnyMod/images/AnthonyIcon.png",
        "res://AnthonyFunnyMod/images/AnthonyIcon.png"
        );
}
