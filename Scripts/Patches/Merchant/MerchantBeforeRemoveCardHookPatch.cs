using AnthonyFunnyMod.Scripts.Relics;
using AnthonyFunnyMod.Scripts.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Runs;
using System.Linq;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Patches.Merchant;

[HarmonyPatch(typeof(MerchantCardRemovalEntry))]
public class MerchantBeforeRemoveCardHookPatch
{
    [HarmonyPrefix]
    [HarmonyPatch("OnTryPurchaseInternal")]
    public static bool BlockCardRemoval(MerchantEntry __instance, ref Task<(bool, int)> __result, MerchantInventory? inventory, bool ignoreCost)
    {
        if (__instance is not MerchantCardRemovalEntry) return true;
        if (!RunManager.Instance.IsInProgress)
        {
            return true;
        }
        Player player = Traverse.Create(__instance).Field("_player").GetValue<Player>();
        if (player == null)
        {
            return true;
        }
        MerchantController? relic = player.Relics.FirstOrDefault(r => r is MerchantController, null) as MerchantController;
        if (relic is not null)
        {
            if (!relic.IsActivate) return true;
            if (relic.WillKill())
            {
                _ = TaskHelper.RunSafely(relic.KillOwnerAsync());
                __result = Task.FromResult((false, 0));
                return false;
            }
            if (!relic.IsMutable) return true;
            if (relic.Clicks == 0)
            {
                MerchantUtils.SpeakForMerchant(MerchantController.Dont_Do_LocString);
            }
            else if (relic.Clicks == 1)
            {
                MerchantUtils.SpeakForMerchant(MerchantController.Not_Good_LocString);
            }
            relic.Clicks++;
            __result = Task.FromResult((false, 0));
            return false;
        }
        return true;
    }
}
