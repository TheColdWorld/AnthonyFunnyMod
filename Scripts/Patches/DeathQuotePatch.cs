using AnthonyFunnyMod.Scripts.Cards;
using AnthonyFunnyMod.Scripts.Relics;
using AnthonyFunnyMod.Scripts.Utils;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.RunHistoryScreen;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using System.Linq;
using static Godot.HttpRequest;

namespace AnthonyFunnyMod.Scripts.Patches;

[HarmonyPatch(typeof(NRunHistory))]
public class DeathQuotePatch
{
    [HarmonyPrefix]
    [HarmonyPatch("GetDeathQuote")]
    public static bool OverrideDeathScreenQuote(RunHistory history, ModelId characterId, GameOverType gameOverType, ref string __result)
    {
        if (history.WasAbandoned)
        {
            if(history.Players.Any(p=>p.Relics.Any(r => ModelDb.GetId<AnthonyKiller>().Equals(r.Id))))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "SMALL_DECK.deathMessage");
                character.AddDetailsTo(quote);
                __result = quote.GetFormattedText();
                return false;
            }
            else if (RunHistoryUtils.HistoryRelicSavePropertyAny<bool>(history, ModelDb.GetId<MerchantController>(), nameof(MerchantController.Killed), TrueIfTrue))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "SMALL_DECK.deathMessage");
                character.AddDetailsTo(quote);
                __result = quote.GetFormattedText();
                return false;
            }
            else if (RunHistoryUtils.HistoryRelicSavePropertyAny<bool>(history, ModelDb.GetId<AnthonyThreeThinkings>(), nameof(AnthonyThreeThinkings.Killed), TrueIfTrue))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "ANTHONY_FUNNY_MOD_RELIC_ANTHONY_THREE_THINKINGS.deathMessage");
                character.AddDetailsTo(quote);
                __result = quote.GetFormattedText();
                return false;
            }
            else if (RunHistoryUtils.HistoryCardSavePropertyAny<bool>(history, ModelDb.GetId<AnthonyForbiddenGrimoireA>(), nameof(AnthonyForbiddenGrimoireA.Killed), TrueIfTrue))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "SMALL_DECK.deathMessage");
                character.AddDetailsTo(quote);
                __result = quote.GetFormattedText();
                return false;
            }
            else if (RunHistoryUtils.HistoryCardSavePropertyAny<bool>(history, ModelDb.GetId<AnthonyForbiddenGrimoireB>(), nameof(AnthonyForbiddenGrimoireB.Killed), TrueIfTrue))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "SMALL_DECK.deathMessage");
                character.AddDetailsTo(quote);
                __result = quote.GetFormattedText();
                return false;
            }
        }
        return true;
    }
    [HarmonyPrefix]
    [HarmonyPatch("LoadDeathQuote")]
    public static bool OverrideRunHistoryDeathQuote(RunHistory history, ModelId characterId, ref MegaRichTextLabel ____deathQuoteLabel)
    {
        if (history.WasAbandoned)
        {
            if (history.Players.Any(p => p.Relics.Any(r => ModelDb.GetId<AnthonyKiller>().Equals(r.Id))))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "SMALL_DECK.deathMessage");
                character.AddDetailsTo(quote);
                ____deathQuoteLabel.Text = quote.GetFormattedText();
                return false;
            }
            else if (RunHistoryUtils.HistoryRelicSavePropertyAny<bool>(history, ModelDb.GetId<MerchantController>(), nameof(MerchantController.Killed), TrueIfTrue))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "SMALL_DECK.deathMessage");
                character.AddDetailsTo(quote);
                ____deathQuoteLabel.Text = quote.GetFormattedText();
                return false;
            }
            else if (RunHistoryUtils.HistoryRelicSavePropertyAny<bool>(history, ModelDb.GetId<AnthonyThreeThinkings>(), nameof(AnthonyThreeThinkings.Killed), TrueIfTrue))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "ANTHONY_FUNNY_MOD_RELIC_ANTHONY_THREE_THINKINGS.deathMessage");
                character.AddDetailsTo(quote);
                ____deathQuoteLabel.Text = quote.GetFormattedText();
                return false;
            }
            else if (RunHistoryUtils.HistoryCardSavePropertyAny<bool>(history, ModelDb.GetId<AnthonyForbiddenGrimoireA>(), nameof(AnthonyForbiddenGrimoireB.Killed), TrueIfTrue))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "SMALL_DECK.deathMessage");
                character.AddDetailsTo(quote);
                ____deathQuoteLabel.Text = quote.GetFormattedText();
                return false;
            }
            else if (RunHistoryUtils.HistoryCardSavePropertyAny<bool>(history, ModelDb.GetId<AnthonyForbiddenGrimoireB>(), nameof(AnthonyForbiddenGrimoireA.Killed), TrueIfTrue))
            {
                CharacterModel character = SaveUtil.CharacterOrDeprecated(characterId);
                LocString quote = new("run_history", "SMALL_DECK.deathMessage");
                character.AddDetailsTo(quote);
                ____deathQuoteLabel.Text = quote.GetFormattedText();
                return false;
            }
        }
        return true;
    }
    private static bool TrueIfTrue(bool v) => v;
}
