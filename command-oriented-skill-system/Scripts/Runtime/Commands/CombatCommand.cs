using SkillSystem.Domain.Common;

namespace SkillSystem.Runtime.Commands
{
    public abstract class CombatCommand
    {
        protected CombatCommand(
            long sequence,
            EntityId ownerId)
        {
            Sequence = sequence;
            OwnerId = ownerId;
        }

        public long Sequence { get; } // 이 커맨드의 고유 흐름 번호
        public EntityId OwnerId { get; } // 이 커맨드를 발생 시킨 유닛의 식별자
    }
}