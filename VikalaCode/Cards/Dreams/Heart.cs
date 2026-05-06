using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Vikala.VikalaCode.Cards;
using Vikala.VikalaCode.Powers;

namespace Vikala.VikalaCode.Cards.Dreams;

public class Heart() : VikalaCard(1, CardType.Power,
    CardRarity.Token, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<HeartPower>(7)];
    protected override HashSet<CardTag> CanonicalTags => [VikalaCard.Dream];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<HeartPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<HeartPower>().UpgradeValueBy(2);
    }
}