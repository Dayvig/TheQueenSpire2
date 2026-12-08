using System.Runtime.Serialization;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace QueenMod2.QueenMod2Code.Cards.Uncommon;

public class Deployment() : QueenMod2Card(0,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyAlly)
{ 
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(0)
    ];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
    ];
    
    public override CardMultiplayerConstraint MultiplayerConstraint
    {
        get => CardMultiplayerConstraint.MultiplayerOnly;
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target == null)
        {
            return;
        }

        List<CardModel> Hive = new List<CardModel>();
        foreach (CardModel m in CardPile.GetCards(play.Card.Owner, PileType.Hand).Where((model => model.Keywords.Contains(QueenMod2Keywords.Hive))))
        {
            Hive.Add(m);
        }

        foreach (CardModel model in Hive)
        {
            await CardPileCmd.AddGeneratedCardToCombat(model.CreateCloneForPlayer(play.Target.Player), PileType.Hand, play.Target.Player);
            await CardPileCmd.RemoveFromCombat(model);
        }

        await CardPileCmd.Draw(choiceContext, Owner);
    }
    
    protected override void OnUpgrade()
    {
        this.AddKeyword(CardKeyword.Retain);
    }
}