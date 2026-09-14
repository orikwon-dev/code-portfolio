using System;
using SkillSystem.Runtime.Combat;
using SkillSystem.Runtime.Movement;
using SkillSystem.Runtime.Execution;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Time;
using SkillSystem.Runtime.Units;

namespace SkillSystem.Runtime.Commands
{
    // 큐에서 나온 커맨드가 실제로 적용 가능한지 확인하고, 적절한 시스템에 넘기는 분배지점 역할을 하는 핸들러
    public sealed class CombatCommandHandler : ICombatCommandHandler
    {
        private readonly ICombatUnitRepository _units;
        private readonly SkillExecutor _executor;
        private readonly IUnitCombatInterrupter _interrupter;
        private readonly IMoveToCastController _moveToCast;
        private readonly IClock _clock;

        public CombatCommandHandler(
            ICombatUnitRepository units,
            SkillExecutor executor,
            IUnitCombatInterrupter interrupter,
            IMoveToCastController moveToCast,
            IClock clock)
        {
            _units = units;
            _executor = executor;
            _interrupter = interrupter;
            _moveToCast = moveToCast;
            _clock = clock;
        }

        public void Handle(CombatCommand command)
        {
            switch (command)
            {
                case SkillCommand skill:
                    HandleSkill(skill);
                    break;
                case ChangeHealthCommand health:
                    HandleHealth(health);
                    break;
                case ApplyBuffCommand buff:
                    HandleBuff(buff);
                    break;
                default:
                    throw new NotSupportedException(
                        command.GetType().Name);
            }
        }

        private void HandleSkill(SkillCommand command)
        {
            var caster = _units.Find(command.OwnerId);

            if (caster == null ||
                !caster.Snapshot.IsAlive ||
                !caster.StateMachine.CanAcceptSkillCommand() ||
                !_executor.CanStart(caster, command))
            {
                command.Reservation.Release();
                return;
            }

            if (!command.Reservation.Commit(_clock.Now))
            {
                command.Reservation.Release();
                return;
            }

            // 실제 스킬 발동을 해야하므로 사거리내로 이동하는 동작은 여기서 중단해서 정리한다.
            _moveToCast.Cancel(caster.Id);
            _executor.Start(caster, command);
        }

        private void HandleHealth(ChangeHealthCommand command)
        {
            var target = _units.Find(command.TargetId);
            var unit = target as ICombatStatusOwner;

            if (unit == null ||
                unit.Health.IsDead)
            {
                return;
            }

            var becameDead = unit.Health.Apply(command);
            if (becameDead)
            {
                _interrupter.Interrupt(
                    command.TargetId,
                    UnitActionState.Dead);
            }
        }

        private void HandleBuff(ApplyBuffCommand command)
        {
            var target = _units.Find(command.TargetId);
            var unit = target as ICombatStatusOwner;

            if (unit == null ||
                unit.Health.IsDead)
            {
                return;
            }

            unit.Buffs.Apply(
                command,
                _clock.Now);
        }
    }
}