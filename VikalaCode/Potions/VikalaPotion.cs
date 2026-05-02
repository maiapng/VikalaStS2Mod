using BaseLib.Abstracts;
using BaseLib.Utils;
using Vikala.VikalaCode.Character;

namespace Vikala.VikalaCode.Potions;

[Pool(typeof(VikalaPotionPool))]
public abstract class VikalaPotion : CustomPotionModel;