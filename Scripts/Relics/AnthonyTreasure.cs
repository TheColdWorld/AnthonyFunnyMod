using AnthonyFunnyMod.Scripts.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Relics;

[RegisterRelic(typeof(EventRelicPool))]
public class AnthonyTreasure : ModRelicTemplate //ANTHONY_FUNNY_MOD_RELIC_ANTHONY_TREASURE
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://images/ui/run_history/treasure.png",
        IconOutlinePath: $"res://images/ui/run_history/treasure.png",
        BigIconPath: $"res://images/ui/run_history/treasure.png"
    );
    public override async Task AfterObtained()
    {
        var card1 = Owner.RunState.CreateCard<PerfectAnthonyDefendCard>(Owner);
        var card2 = Owner.RunState.CreateCard<PerfectAnthonyStrikeCard>(Owner);
        CardCmd.PreviewCardPileAdd([await CardPileCmd.Add(card2, MegaCrit.Sts2.Core.Entities.Cards.PileType.Deck), await CardPileCmd.Add(card1, MegaCrit.Sts2.Core.Entities.Cards.PileType.Deck)], 2f);
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromCard<PerfectAnthonyStrikeCard>(),
        HoverTipFactory.FromCard<PerfectAnthonyDefendCard>()
        ];

}
