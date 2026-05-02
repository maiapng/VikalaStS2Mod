using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Vikala.VikalaCode.Cards;
using Vikala.VikalaCode.Powers;

namespace Vikala.VikalaCode.Cards.Dreams;

public class Heart() : VikalaCard(1, CardType.Power,
    CardRarity.Basic, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<HeartPower>(4)];
    protected override HashSet<CardTag> CanonicalTags => [VikalaCard.Dream];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<HeartPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {

    }
}