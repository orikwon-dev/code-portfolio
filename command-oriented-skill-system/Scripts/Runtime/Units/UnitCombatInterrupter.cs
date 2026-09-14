using System;
using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Execution;
using SkillSystem.Runtime.Movement;
using SkillSystem.Runtime.Skills;

namespace SkillSystem.Runtime.Units
{
    public sealed class UnitCombatInterrupter : IUnitCombatInterrupter
    {
        private readonly ICombatUnitRepository _units;
        private readonly SkillExecutor _executor;
        private readonly IMoveToCastController _moveToCast;

        public UnitCombatInterrupter(
            ICombatUnitRepository units,
            SkillExecutor executor,
            IMoveToCastController moveToCast)
        {
            _units = units;
            _executor = executor;
            _moveToCast = moveToCast;
        }
        
        public void Interrupt(EntityId unitId, UnitActionState nextState)
        {
            var unit = _units.Find(unitId);

            if (unit == null)
            {
                return;                
            }

            if (unit.StateMachine.Current == UnitActionState.Dead)
            {
                return;
            }
            
            _moveToCast.Cancel(unitId);
            _executor.CancelByCaster(unitId);

            if (!unit.StateMachine.TryTransition(nextState))
            {
                throw new InvalidOperationException(
                    $"Cannot interrupt {unitId}: " + 
                    $"{unit.StateMachine.Current} -> {nextState}");
            }
        }
    }
}