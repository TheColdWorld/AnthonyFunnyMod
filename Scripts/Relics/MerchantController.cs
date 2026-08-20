using AnthonyFunnyMod.Scripts.Utils;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Relics;

[RegisterRelic(typeof(EventRelicPool))]
public sealed class MerchantController : ModRelicTemplate //ANTHONY_FUNNY_MOD_RELIC_MERCHANT_CONTROLLER
{
    public static readonly LocString Dont_Do_LocString = new("merchant_room", "MERCHANT.cardRemovalFail.dontDo");
    public static readonly LocString Not_Good_LocString = new("merchant_room", "MERCHANT.cardRemovalFail.notGood");
    public override RelicAssetProfile AssetProfile => new(
        "res://images/relics/circlet.png",
        "res://images/atlases/relic_outline_atlas.sprites/circlet.tres", 
        "res://images/relics/circlet.png"
        );
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new("CostDecrease", 0.75m), new("CostIncrease", 2.0m), new("KillTimes", 5)];
    private bool _activate = false;
    private bool _killed = false;
    [SavedProperty]
    public bool Killed
    {
        get => _killed;
        set
        {
            AssertMutable();
            _killed = value;
        }
    }
    [SavedProperty]
    public bool IsActivate
    {
        get => _activate;
        set
        {
            AssertMutable();
            _activate = value;
        }
    }
    private byte _clicks = 0;
    public byte Clicks
    {
        get => _clicks;
        set
        {
            AssertMutable();
            _clicks = value;
        }
    }
    public bool WillKill() => _activate && Clicks >= MAX_CLICKS;
    public const byte MAX_CLICKS = 2;
    public override bool ShowCounter => GetRelicStage() == Stage.RestrictTimes;
    public override int DisplayAmount
        => ShowCounter
            ? GetRelicStage() == Stage.RestrictTimes
                ? DynamicVars["KillTimes"].IntValue - Owner.ExtraFields.CardShopRemovalsUsed
                : 0
            : 0;

    public static Stage GetRelicStage()
    {
        return RunManager.Instance.AscensionManager.HasLevel(AscensionLevel.Inflation)
            ? RunManager.Instance.AscensionManager.HasLevel(AscensionLevel.DeadlyEnemies) ?
                Stage.Death //value>=9
                : Stage.RestrictTimes//6<=value<=8
            : Stage.IncreaseCost;//value<6
    }
    public enum Stage
    {
        IncreaseCost, RestrictTimes, Death
    }
    public override async Task AfterObtained()
    {
        if (RunManager.Instance.AscensionManager.HasLevel(AscensionLevel.DeadlyEnemies) && IsMutable) IsActivate = true;
    }
    public override async Task AfterItemPurchased(Player player, MerchantEntry itemPurchased, int goldSpent)
    {
        if (!IsMutable) return;
        if (WillKill())
        {
            await KillOwnerAsync();
        }
        if (GetRelicStage() == Stage.RestrictTimes && DynamicVars["KillTimes"].IntValue - Owner.ExtraFields.CardShopRemovalsUsed == 0)
        {
            IsActivate = true;
        }

    }
    public override decimal ModifyMerchantPrice(Player player, MerchantEntry entry, decimal cost)
    {
        return entry is MerchantCardRemovalEntry
            ? (1m + DynamicVars["CostIncrease"].BaseValue) * cost
            : (1m - DynamicVars["CostDecrease"].BaseValue) * cost;
    }

    public Task KillOwnerAsync()
    {
        Killed = true;
        return CreaturesUtils.KillAllAsync(Owner.Creature);
    }
}
