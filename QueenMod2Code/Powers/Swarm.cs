using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Hooks;
using QueenMod2.QueenMod2Code.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace QueenMod2.QueenMod2Code.Powers;

public class Swarm : QueenMod2Power, IHasSecondAmount
{
    public override void setConditionalType(Creature target)
    {
        base.setConditionalType(target);
        conditionalType = target.IsEnemy ? PowerType.Debuff : PowerType.Buff;
    }
    
    //Loads from QueenMod2/images/powers/your_power.png
    public override string CustomPackedIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".PowerImagePath();
        }
    }

    public override string CustomBigIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".BigPowerImagePath();
        }
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new("Decrement", 1),
        new("TrueAmount", 0M)
    ];
    

    public Decimal getTotalAmount(Creature owner)
    {
        Decimal modifiedAmount = this.Amount;
        if (owner.HasPower(ModelDb.Power<Pheremone>().Id))
        {
            Pheremone pher = owner.GetPower<Pheremone>();
            modifiedAmount *= pher.getFinalMultiplier();
        }
        DynamicVars["TrueAmount"].BaseValue = modifiedAmount;
        InvokeDisplayAmountChanged();
        return modifiedAmount;
    }

    public override bool ShouldPlayVfx
    {
        get
        {
            return false;
        }
    }

    public override PowerType Type => conditionalTypeSet ? conditionalType : PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;
    public override Color AmountLabelColor => _normalAmountLabelColor;
    
    public override async Task BeforeSideTurnEndEarly(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        Swarm swarmPower = this;
        if (side != swarmPower.Owner.Side)
            return;
        if (side == CombatSide.Player && participants.Contains<Creature>(Owner))
        {
            await this.TriggerSwarm(false, true);
        }
    }
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side == CombatSide.Enemy && participants.Contains<Creature>(Owner))
        {
            await this.TriggerSwarm(true, true);
        }
    }
    
    public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(
        HealthBarForecastContext context)
    {
        Decimal modifiedAmount = this.Amount;
        if (Owner.HasPower(ModelDb.Power<Pheremone>().Id))
        {
            Pheremone pher = Owner.GetPower<Pheremone>();
            modifiedAmount *= pher?.getFinalMultiplier() ?? 1M;
        }
        DynamicVars["TrueAmount"].BaseValue = modifiedAmount;
        Decimal num2 = Hook.ModifyDamage(this.Owner.CombatState.RunState, this.Owner.CombatState, this.Owner, (Creature) Applier, (Decimal) (modifiedAmount), ValueProp.Unblockable | ValueProp.Unpowered, (CardModel) null, (CardPlay) null, ModifyDamageHookType.All, CardPreviewMode.None, out IEnumerable<AbstractModel> _);
        if (Type.Equals(PowerType.Debuff))
        {
            return
            [
                new HealthBarForecastSegment((int)num2, new Color(0.9f, 0.85f, 0f), HealthBarForecastDirection.FromRight, 10,
                    null, null)
            ];
        }
        return (IEnumerable<HealthBarForecastSegment>) Array.Empty<HealthBarForecastSegment>();
    }

    
    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature creature,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        Swarm power = this;
        if (power.Applier.IsDead || creature != power.Owner)
            return;
        power.Flash();
        MainFile.Logger.Info("Attempting to apply"+power.Amount+" Swarm to" + power.Applier.LogName);
        await PowerCmd.Apply<Swarm>(choiceContext, power.Applier, power.Amount, power.Applier, (CardModel) null);
    }

    public async Task TriggerSwarm(bool isDamage, bool decrement)
    {
        Flash();
        if (isDamage)
        {
            await CreatureCmd.Damage((PlayerChoiceContext)new ThrowingPlayerChoiceContext(), Owner,
                (Decimal)getTotalAmount(Owner), ValueProp.Unblockable | ValueProp.Unpowered, null,
                null);
            if (Owner.IsAlive && decrement)
                await PowerCmd.Decrement(this);
            else
                await Cmd.CustomScaledWait(0.1f, 0.25f);
        }
        else
        {
            Decimal num = await CreatureCmd.GainBlock(Owner,
                (Decimal)getTotalAmount(Owner), ValueProp.Unpowered, (CardPlay)null);
            if (Owner.IsAlive && decrement)
                await PowerCmd.Decrement(this);
            else
                await Cmd.CustomScaledWait(0.1f, 0.25f);
        }
    }

    public string GetSecondAmount()
    {
        bool hasPheromone = false;
        Decimal modifiedAmount = this.Amount;
        if (Owner.HasPower(ModelDb.Power<Pheremone>().Id))
        {
            Pheremone pher = Owner.GetPower<Pheremone>();
            hasPheromone = true;
            modifiedAmount *= pher.getFinalMultiplier();
        }
        DynamicVars["TrueAmount"].BaseValue = modifiedAmount;
        if (hasPheromone)
        {
            Pheremone pher = Owner.GetPower<Pheremone>();
            return (DynamicVars["TrueAmount"].IntValue).ToString();
        }
        return null;
    }
}