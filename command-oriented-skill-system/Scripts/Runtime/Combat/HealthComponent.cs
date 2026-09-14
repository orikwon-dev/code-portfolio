using System;
using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Commands;

namespace SkillSystem.Runtime.Combat
{
    public sealed class HealthComponent
    {
        public HealthComponent(
            EntityId ownerId,
            int maximum)
        {
            OwnerId = ownerId;
            Maximum = maximum;
            Current = maximum;
        }
        
        public EntityId OwnerId { get; }
        public int Maximum { get; }
        public int Current { get; private set; }
        public bool IsDead => Current <= 0;

        // 반환값: 체력 변화 커맨드 결과로 사망했는가?
        public bool Apply(
            ChangeHealthCommand command)
        {
            if (IsDead)
            {
                return false;
            }

            Current = Math.Clamp(
                Current + command.Delta,
                0, Maximum);

            return IsDead;
        }
    }
}