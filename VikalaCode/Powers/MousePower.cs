using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Vikala.VikalaCode.Powers;

public class MousePower : VikalaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player) return;
        Console.WriteLine(Amount);
        int triggerCount = Amount;
        for (var i = 0; i < triggerCount; i++)
        {
            await PowerCmd.Decrement(this);
            Creature target = Owner.Player.RunState.Rng.CombatTargets.NextItem<Creature>(CombatState.HittableEnemies);
            await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), target, new DamageVar(1, ValueProp.Unblockable | ValueProp.Unpowered), Owner);
        }
    }
}