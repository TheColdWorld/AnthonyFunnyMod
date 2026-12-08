using AnthonyFunnyMod.Scripts.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs.History;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Relics;

[RegisterRelic(typeof(EventRelicPool))]
public class AnthonyForbiddenGrimoire : ModRelicTemplate //ANTHONY_FUNNY_MOD_RELIC_ANTHONY_FORBIDDEN_GRIMOIRE
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override RelicAssetProfile AssetProfile => new(
        "res://images/relics/dusty_tome.png",
        "res://images/atlases/relic_outline_atlas.sprites/dusty_tome.tres",
        "res://images/relics/dusty_tome.png"
        );
    public override async Task AfterObtained()
    {
        CardModel[] cards = [
            Owner.RunState.CreateCard<AnthonyForbiddenGrimoireA>(Owner),
            Owner.RunState.CreateCard<AnthonyForbiddenGrimoireB>( Owner)
        ];
        CardModel? chosen = await CardSelectCmd.FromChooseACardScreen(new BlockingPlayerChoiceContext(), cards, Owner, true);
        if (chosen is not null)
        {
            CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(chosen, PileType.Deck));
        }
        foreach (CardModel item in cards)
        {
            if (item != chosen)
            {
                base.Owner.RunState.CurrentMapPointHistoryEntry?.GetEntry(base.Owner.NetId).CardChoices.Add(new CardChoiceHistoryEntry(item, wasPicked: false));

            }
        }
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromCard<AnthonyForbiddenGrimoireA>(),
        HoverTipFactory.FromCard<AnthonyForbiddenGrimoireB>()
        ];
}
