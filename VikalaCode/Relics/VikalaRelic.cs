using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Vikala.VikalaCode.Character;
using Vikala.VikalaCode.Extensions;
using Godot;

namespace Vikala.VikalaCode.Relics;

[Pool(typeof(VikalaRelicPool))]
public abstract class VikalaRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}