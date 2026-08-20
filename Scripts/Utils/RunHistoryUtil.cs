using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using System;
using System.Runtime.CompilerServices;

namespace AnthonyFunnyMod.Scripts.Utils;

public static class RunHistoryUtils
{
    public static bool HistoryRelicSavePropertyAny<T>(in RunHistory history, in ModelId relicid, string propertyName, in Func<T, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(history, nameof(history));
        ArgumentNullException.ThrowIfNull(relicid, nameof(relicid));
        ArgumentNullException.ThrowIfNull(propertyName, nameof(propertyName));
        ArgumentNullException.ThrowIfNull(condition, nameof(condition));
        SavedPropsType type = GetSavedPropsType<T>();
        foreach (var player in history.Players)
        {
            foreach (var relic in player.Relics)
            {
                if (relicid.Equals(relic.Id))
                {
                    if (relic.Props is null) continue;
                    switch (type)
                    {
                        case SavedPropsType.Int32:
                            if (relic.Props.ints is null) continue;
                            foreach (var prop in relic.Props.ints)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.Boolean:
                            if (relic.Props.bools is null) continue;
                            foreach (var prop in relic.Props.bools)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.Int32Array:
                            if (relic.Props.intArrays is null) continue;
                            foreach (var prop in relic.Props.intArrays)
                            {
                                if (prop.name == propertyName && condition(Unsafe.BitCast<int[], T>(prop.value))) return true;
                            }
                            break;
                        case SavedPropsType.String:
                            if (relic.Props.strings is null) continue;
                            foreach (var prop in relic.Props.strings)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.ModelId:
                            if (relic.Props.modelIds is null) continue;
                            foreach (var prop in relic.Props.modelIds)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.Card:
                            if (relic.Props.cards is null) continue;
                            foreach (var prop in relic.Props.cards)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.CardArray:
                            if (relic.Props.cardArrays is null) continue;
                            foreach (var prop in relic.Props.cardArrays)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        default:
                            throw new Exception($"[Internal Exception] {type} is not a vaild result ");
                    }
                }
            }
        }
        return false;
    }
    public static bool HistoryCardSavePropertyAny<T>(in RunHistory history, in ModelId cardId, string propertyName, in Func<T, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(history, nameof(history));
        ArgumentNullException.ThrowIfNull(cardId, nameof(cardId));
        ArgumentNullException.ThrowIfNull(propertyName, nameof(propertyName));
        ArgumentNullException.ThrowIfNull(condition, nameof(condition));
        SavedPropsType type = GetSavedPropsType<T>();
        foreach (var player in history.Players)
        {
            foreach (var card in player.Deck)
            {
                if (cardId.Equals(card.Id))
                {
                    if (card.Props is null) continue;
                    switch (type)
                    {
                        case SavedPropsType.Int32:
                            if (card.Props.ints is null) continue;
                            foreach (var prop in card.Props.ints)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.Boolean:
                            if (card.Props.bools is null) continue;
                            foreach (var prop in card.Props.bools)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.Int32Array:
                            if (card.Props.intArrays is null) continue;
                            foreach (var prop in card.Props.intArrays)
                            {
                                if (prop.name == propertyName && condition(Unsafe.BitCast<int[], T>(prop.value))) return true;
                            }
                            break;
                        case SavedPropsType.String:
                            if (card.Props.strings is null) continue;
                            foreach (var prop in card.Props.strings)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.ModelId:
                            if (card.Props.modelIds is null) continue;
                            foreach (var prop in card.Props.modelIds)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.Card:
                            if (card.Props.cards is null) continue;
                            foreach (var prop in card.Props.cards)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        case SavedPropsType.CardArray:
                            if (card.Props.cardArrays is null) continue;
                            foreach (var prop in card.Props.cardArrays)
                            {
                                if (prop.name == propertyName && prop.value is T t && condition(t)) return true;
                            }
                            break;
                        default:
                            throw new Exception($"[Internal Exception] {type} is not a vaild result ");
                    }
                }
            }
        }
        return false;
    }
    private enum SavedPropsType
    {
        Int32, Int32Array, Boolean, String, ModelId, Card, CardArray
    }

    private static SavedPropsType GetSavedPropsType<T>()
    {
        Type type = typeof(T);
        if (type == typeof(int)) return SavedPropsType.Int32;
        else if (type == typeof(bool)) return SavedPropsType.Boolean;
        else if (type == typeof(int[])) return SavedPropsType.Int32Array;
        else if (type == typeof(string)) return SavedPropsType.String;
        else if (type == typeof(ModelId)) return SavedPropsType.ModelId;
        else if (type == typeof(SerializableCard)) return SavedPropsType.Card;
        else if (type == typeof(SerializableCard[])) return SavedPropsType.CardArray;
        else throw new NotSupportedException($"Given Type {type.Name} is not supported for RunHistory Relic Saved Property check");
    }
}
