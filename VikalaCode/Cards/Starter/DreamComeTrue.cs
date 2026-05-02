using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Random;
using Vikala.VikalaCode.Cards;
using Vikala.VikalaCode.Cards.Dreams;
using Vikala.VikalaCode.Character;

namespace Vikala.VikalaCode.Cards.Starter;

public class DreamComeTrue() : VikalaCard(1,
    CardType.Attack, CardRarity.Basic,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var cardList = Owner.Character.CardPool.AllCards.Where(card => card.Tags.Contains(VikalaCard.Dream));
        var card = CardFactory.GetDistinctForCombat(Owner, cardList, 1, Owner.RunState.Rng.CombatCardGeneration).First();
        if (IsUpgraded) CardCmd.Upgrade(card);
        card.SetToFreeThisTurn();
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner);
    }

    protected override void OnUpgrade()
    {
        
    }
}