using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace QueenMod2.QueenMod2Code.Character;

public class HiveCmd() : CustomSingletonModel(true, true)
{
    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (card.Keywords.Contains(QueenMod2Keywords.Hive))
        {
            await CardPileCmd.Draw(choiceContext, card.Owner);
        }
    }
}