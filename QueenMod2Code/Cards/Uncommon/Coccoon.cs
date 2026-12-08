using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using QueenMod2.QueenMod2Code.Powers;

namespace QueenMod2.QueenMod2Code.Cards.Uncommon;

public class Coccoon() : QueenMod2Card(3,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<Pheremone>(2M),
        new BlockVar(12M, ValueProp.Move),
        new PowerVar<Swarm>(4M)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [        
        HoverTipFactory.FromPower(ModelDb.Power<Pheremone>())
    ];
    
    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>() { MainFile.CommandCard };
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Coccoon coccoon = this;
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<Swarm>(choiceContext, coccoon.Owner.Creature, DynamicVars["Swarm"].BaseValue, coccoon.Owner.Creature, this, false);
        await PowerCmd.Apply<Pheremone>(choiceContext, coccoon.Owner.Creature, DynamicVars["Pheremone"].BaseValue, coccoon.Owner.Creature, this, false);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2M);
        DynamicVars["Swarm"].UpgradeValueBy(2M);
    }
}