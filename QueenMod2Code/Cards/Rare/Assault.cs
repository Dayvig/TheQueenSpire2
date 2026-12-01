using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using QueenMod2.QueenMod2Code.Cards.Generated;
using QueenMod2.QueenMod2Code.Character;

namespace QueenMod2.QueenMod2Code.Cards.Rare;

public class Assault() : QueenMod2Card(2,
    CardType.Attack, CardRarity.Rare,
    TargetType.AnyEnemy)
{ 
    static Decimal hitsThisTurn = 0;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(2M, ValueProp.Move),
        (DynamicVar) new RepeatVar(12)
    ];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Assault assault = this;
        AttackCommand attackCommand = await DamageCmd.Attack(assault.DynamicVars.Damage.IntValue).FromCard(assault, play).WithHitCount(assault.DynamicVars.Repeat.IntValue).Targeting(play.Target).BeforeDamage((Func<Task>) (() =>
            {
                NFireBurstVfx child = NFireBurstVfx.Create(play.Target, 0.75f);
                if (child == null)
                    return Task.CompletedTask;
                SfxCmd.Play("event:/sfx/characters/attack_fire");
                NCombatRoom instance = NCombatRoom.Instance;
                if (instance != null)
                    instance.CombatVfxContainer.AddChildSafely((Node) child);
                return Task.CompletedTask;
            })).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Repeat.UpgradeValueBy(4);
    }
}