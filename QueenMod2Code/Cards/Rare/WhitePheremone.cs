using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using QueenMod2.QueenMod2Code.Powers;

namespace QueenMod2.QueenMod2Code.Cards.Rare;

public class WhitePheremone() : QueenMod2Card(2,
    CardType.Power, CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new ("Pheremones", 2M),
        new ("PercentIncrease", 50M)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower(ModelDb.Power<Pheremone>()),
    ];  
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<ReinePower>(choiceContext, Owner.Creature,
            DynamicVars["PercentIncrease"].IntValue,
            Owner.Creature, (CardModel)this);
        await PowerCmd.Apply<Pheremone>(choiceContext, play.Target,
            DynamicVars["Pheremones"].IntValue,
            Owner.Creature, (CardModel)this);
        await PowerCmd.Apply<Pheremone>(choiceContext, Owner.Creature,
            DynamicVars["Pheremones"].IntValue,
            Owner.Creature, (CardModel)this);
    }
    
    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
    }
}