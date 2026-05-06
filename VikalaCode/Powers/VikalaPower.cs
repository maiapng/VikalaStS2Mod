using BaseLib.Abstracts;
using BaseLib.Extensions;
using Vikala.VikalaCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Vikala.VikalaCode.Powers;

public abstract class VikalaPower : CustomPowerModel
{
    //Loads from Vikala/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        return base.AfterPlayerTurnStart(choiceContext, player);
    }
}