using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using QueenMod2.QueenMod2Code.Cards;
using QueenMod2.QueenMod2Code.Powers;

namespace QueenMod2.QueenMod2Code.DepreciatedCards;

[Pool(typeof(DeprecatedCardPool))]
public class CommandReturn() : QueenMod2Card(1,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(6M, ValueProp.Move),
        new ("Pheremones", 1)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<Pheremone>()
    ];
    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>() { MainFile.CommandCard };
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        CommandReturn order = this;
        await CreatureCmd.GainBlock(order.Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<Pheremone>(choiceContext, order.Owner.Creature,
            DynamicVars["Pheremones"].IntValue,
            order.Owner.Creature, (CardModel)this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2M);
    }
}