using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Vikala.VikalaCode.Cards;
using Vikala.VikalaCode.Character;
using Vikala.VikalaCode.Powers;

namespace Vikala.VikalaCode.Cards.Common;

public class AQuickNap() : VikalaCard(1, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        for (var i = 0; i < 3; i++)
        {
            var card = Dreaming.GetDream(Owner);
            CardCmd.PreviewCardPileAdd( await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, Owner));
        }
        await CommonActions.ApplySelf<EnergyNextTurnPower>(choiceContext, this, DynamicVars.Energy.BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1);
    }
}