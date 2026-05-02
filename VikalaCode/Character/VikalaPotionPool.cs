using BaseLib.Abstracts;
using Vikala.VikalaCode.Extensions;
using Godot;

namespace Vikala.VikalaCode.Character;

public class VikalaPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Vikala.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}