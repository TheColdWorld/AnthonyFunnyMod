using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using System.Collections.Generic;
using System.Reflection;

namespace AnthonyFunnyMod.Scripts.Utils;

public static class MerchantUtils
{
    public static void SpeakForMerchant(LocString message)
    {
        NMerchantRoom? room = NMerchantRoom.Instance;
        if (room is null) return;
        if (room.Inventory is null) return;
        NMerchantInventory inventory = room.Inventory;
        NMerchantDialogue dialogue = Traverse.Create(inventory).Field("_merchantDialogue").GetValue<NMerchantDialogue>();
        MethodInfo method = AccessTools.Method(typeof(NMerchantDialogue), "ShowRandom", [typeof(IEnumerable<LocString>)]);
        if (dialogue is not null && method is not null)
        {
            method.Invoke(dialogue, [new LocString[1] { message }]);
        }
    }
}
