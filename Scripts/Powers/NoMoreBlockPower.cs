using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Powers;

[RegisterPower]
public class NoMoreBlockPower : ModPowerTemplate
{
    public override PowerAssetProfile AssetProfile => new("res://images/powers/no_block_power.png", "res://images/powers/no_block_power.png");
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
        {
            if (Owner.Block > Amount)
            {
                Owner.LoseBlockInternal(Owner.Block - Amount);
                Flash();
            }
            await PowerCmd.Remove(this);
        }
    }
    public override Decimal ModifyBlockMultiplicative(Creature target, Decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target == Owner)
        {
            if (target.Block + block >= Amount)
            {
                return (Amount - target.Block) / block;
            }
        }
        return 1m;
    }
}
