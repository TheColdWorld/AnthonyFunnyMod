using AnthonyFunnyMod.Scripts.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AnthonyFunnyMod.Scripts.Relics;

[RegisterRelic(typeof(EventRelicPool))]
public class AnthonyThreeThinkings : ModRelicTemplate //ANTHONY_FUNNY_MOD_RELIC_ANTHONY_THREE_THINKINGS
{
    private readonly ModelId bowlBugRockId = ModelDb.GetId<BowlbugRock>();
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override RelicAssetProfile AssetProfile => new(
        "res://images/relics/fencing_manual.png",
        "res://images/atlases/relic_outline_atlas.sprites/fencing_manual.tres",
        "res://images/relics/fencing_manual.png"
        );
    public override Task AfterObtained() => RewardsCmd.OfferCustom(Owner, [new RelicReward(RelicRarity.Common, Owner), new RelicReward(RelicRarity.Uncommon, Owner), new RelicReward(RelicRarity.Rare, Owner)]);
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(5), new CardsVar(30)];
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!IsMutable) return;
        if (!Invoked && participants.Contains(Owner.Creature))
        {
            Invoked = true;
            foreach (var creature in combatState.Enemies)
            {
                if (bowlBugRockId.Equals(creature.ModelId))
                {
                    Flash();
                    await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), creature, DynamicVars.Strength.BaseValue, null, null, true);
                }
            }
        }
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];
    public override Task AfterActEntered() => Killed ? CreaturesUtils.KillAllAsync() : Task.CompletedTask;
    public override Task BeforeActEntered()
    {
        if (Owner.RunState.CurrentActIndex >= 2)
        {
            if (Owner.Deck.Cards.Count < DynamicVars.Cards.IntValue)
            {
                Killed = true;
            }
        }
        return Task.CompletedTask;
    }
    public override Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!IsMutable) return Task.CompletedTask;
        if (cardPlay.Card.Type == CardType.Attack && !AttackExhausted)
        {
            AttackExhausted = true;
            return CardCmd.Exhaust(choiceContext, cardPlay.Card, false, false); ;
        }
        if (cardPlay.Card.Type == CardType.Skill && !SkillExhausted)
        {
            SkillExhausted = true;
            return CardCmd.Exhaust(choiceContext, cardPlay.Card, false, false);
        }
        return Task.CompletedTask;
    }
    public override async Task BeforeCombatStart()
    {
        if (!IsMutable) return;
        AttackExhausted = false;
        SkillExhausted = false;
        Invoked = false;
    }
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
    private bool _skillExhaustThisTurn = false;
    public bool SkillExhausted
    {
        get => _skillExhaustThisTurn;
        set
        {
            AssertMutable();
            _skillExhaustThisTurn = value;
        }
    }
    private bool _attackExhaustThisTurn = false;
    public bool AttackExhausted
    {
        get => _attackExhaustThisTurn;
        set
        {
            AssertMutable();
            _attackExhaustThisTurn = value;
        }
    }
    private bool _invoked = false;
    public bool Invoked
    {
        get => _invoked;
        set
        {
            AssertMutable();
            _invoked = value;
        }
    }
}
