using SkillSystem.Domain.Common;

namespace SkillSystem.Runtime.Units
{
    public interface IUnitCombatInterrupter
    {
        void Interrupt(
            EntityId unitId,
            UnitActionState nextState);
    }
}