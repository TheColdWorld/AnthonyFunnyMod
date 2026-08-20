using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Relics;

[RegisterRelic(typeof(EventRelicPool))]
public class MiniDoormaker : ModRelicTemplate // ANTHONY_FUNNY_MOD_RELIC_MINI_DOORMAKER
{
    private int _stage0ExhaustedCards = 0;
    private int _stage1DrawCards = 0;
    private int _stage2PlayerCards = 0;
    public override RelicRarity Rarity => RelicRarity.Ancient;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new ("Stage",0),//当前状态

        new ("Stage0ExhaustedCards",2),//饥饿形态消耗卡牌的判断数量
        new ("Stage0Power",1),//饥饿阶段获取的效果等级

        new ("Stage1DrawCards",4),//细看形态抽的牌的判断数量
        new ("Stage1NewDrawCards",1),//细看形态抽到牌的数量

        new ("Stage2PlayedCards",3),//紧握形态打出的牌的判断数量
        new ("Stage2Energy",1)//紧握形态提供的能量数
    ];
    private static readonly RelicAssetProfile fallbackAssetProfile = new(
        IconPath: $"res://AnthonyFunnyMod/images/relics/{nameof(MiniDoormaker)}.png",
        IconOutlinePath: $"res://AnthonyFunnyMod/images/relics/{nameof(MiniDoormaker)}.png",
        BigIconPath: $"res://AnthonyFunnyMod/images/relics/{nameof(MiniDoormaker)}.png"
    );
    public override RelicAssetProfile AssetProfile => ResourceLoader.Exists("res://images/ui/run_history/doormaker_boss.png")
        ? new("res://images/ui/run_history/doormaker_boss.png", "res://images/ui/run_history/doormaker_boss.png", "res://images/ui/run_history/doormaker_boss.png")
        : fallbackAssetProfile;
    [SavedProperty]
    public int Stage
    {
        get => DynamicVars["Stage"].IntValue;
        set
        {
            AssertMutable();
            DynamicVars["Stage"].BaseValue = value;
        }
    }
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (DynamicVars["Stage"].IntValue == 2)//处于紧握形态
        {
            _stage2PlayerCards++;
            if (_stage2PlayerCards == DynamicVars["Stage2PlayedCards"].IntValue)//触发
            {
                _stage2PlayerCards = 0;//重置
                Flash();
                await PlayerCmd.GainEnergy(DynamicVars["Stage2Energy"].IntValue, Owner);
            }
            InvokeDisplayAmountChanged();
        }
    }
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature))//判断是否为持有者的回合
        {
            if (DynamicVars["Stage"].IntValue == 2)
            {
                DynamicVars["Stage"].BaseValue = 0;//重置
            }
            else
            {
                DynamicVars["Stage"].UpgradeValueBy(1);//自增
            }
            _stage2PlayerCards = 0;
            _stage1DrawCards = 0;
            _stage0ExhaustedCards = 0;
            InvokeDisplayAmountChanged();
        }
    }
    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (DynamicVars["Stage"].IntValue == 0 && card.Owner == Owner)//当处于饥饿形态且持有者的卡牌被消耗时
        {
            _stage0ExhaustedCards++;//更新数据
            if (_stage0ExhaustedCards == DynamicVars["Stage0ExhaustedCards"].IntValue)//达到条件
            {

                _stage0ExhaustedCards = 0;//重置
                Flash();
                if (Owner.Character is Defect)
                {
                    await PowerCmd.Apply<FocusPower>(choiceContext, Owner.Creature, DynamicVars["Stage0Power"].IntValue, Owner.Creature, null, false);
                }
                else
                {
                    await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, DynamicVars["Stage0Power"].IntValue, Owner.Creature, null, false);
                }
            }
            InvokeDisplayAmountChanged();
        }
    }
    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (DynamicVars["Stage"].IntValue == 1 && card.Owner == Owner)//当处于细看形态且持有者抽牌
        {
            _stage1DrawCards++;//更新数据
            if (_stage1DrawCards == DynamicVars["Stage1DrawCards"].IntValue)//条件到达
            {
                _stage1DrawCards = 0;//重置
                await CardPileCmd.Draw(choiceContext, DynamicVars["Stage1NewDrawCards"].BaseValue, Owner);
                Flash();
            }
            InvokeDisplayAmountChanged();
        }
    }
    public override int DisplayAmount => DynamicVars["Stage"].IntValue switch
    {
        0 => _stage0ExhaustedCards,
        1 => _stage1DrawCards,
        2 => _stage2PlayerCards,
        _ => 0,
    };
    public override bool ShowCounter => DynamicVars["Stage"].IntValue >= 0 && DynamicVars["Stage"].IntValue <= 2;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<FocusPower>(),
        HoverTipFactory.ForEnergy(this)
        ];
    protected override bool IncludeEnergyHoverTip => true;

    //DynamicVars["Stage"].BaseValue = MiniDoormakerStage.SavedData.Get(Owner).Stage;//进入房间时与存档数据同步
}
