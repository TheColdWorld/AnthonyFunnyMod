using AnthonyFunnyMod.Scripts.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Relics;

[RegisterRelic(typeof(EventRelicPool))]
public class AnthonyKiller : ModRelicTemplate //ANTHONY_FUNNY_MOD_RELIC_ANTHONY_KILLER
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override RelicAssetProfile AssetProfile => new("res://images/relics/book_repair_knife.png", "res://images/atlases/relic_outline_atlas.sprites/book_repair_knife.tres ", "res://images/relics/book_repair_knife.png");
    public override Task AfterObtained() => CreaturesUtils.KillAllAsync();
}
