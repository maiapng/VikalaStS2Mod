using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Vikala.VikalaCode.Cards;
using Vikala.VikalaCode.Character;

namespace Vikala.VikalaCode.Cards.Uncommon;

public class SurpriseGift() : VikalaCard(0,
    CardType.Attack, CardRarity.Basic,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        
    }
    
    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card != this) return;
        await CardCmd.Exhaust(choiceContext, this);
        for (var i = 0; i < 2; i++)
            await CardPileCmd.AddGeneratedCardToCombat(Dreaming.GetDream(Owner), PileType.Hand, Owner);
    }

    protected override void OnUpgrade()
    {

    }
}