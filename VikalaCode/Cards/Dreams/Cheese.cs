using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Vikala.VikalaCode.Cards;

namespace Vikala.VikalaCode.Cards.Dreams;


public class Cheese() : VikalaCard(1, CardType.Skill,
    CardRarity.Token, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    protected override HashSet<CardTag> CanonicalTags => [VikalaCard.Dream];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];


    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.Draw(this, choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}