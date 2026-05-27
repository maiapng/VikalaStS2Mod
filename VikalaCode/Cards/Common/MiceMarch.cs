using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Vikala.VikalaCode.Cards;
using Vikala.VikalaCode.Powers;

namespace Vikala.VikalaCode.Cards.Common;

public class MiceMarch() : VikalaCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FantasyFestivalPower>(1)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<FantasyFestivalPower>(choiceContext, this);
        // await CommonActions.ApplySelf<MousePower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {

    }
}