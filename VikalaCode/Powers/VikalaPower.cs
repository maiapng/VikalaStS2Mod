using BaseLib.Abstracts;
using BaseLib.Extensions;
using Vikala.VikalaCode.Extensions;
using Godot;

namespace Vikala.VikalaCode.Powers;

public abstract class VikalaPower : CustomPowerModel
{
    //Loads from Vikala/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}