using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Vikala.VikalaCode.Powers;

public class HeartPower : VikalaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyHpLostAfterOstyLate(Creature target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource)
    {
        if (target != Owner)
        {
            return amount;
        }
        if (amount > 0) Flash();
        SetAmount(Amount - (int)amount);
        if (Amount <= 0)
        {
            PowerCmd.Remove(this);
        }
        return Math.Max(0, amount - Amount);
    }
    
}