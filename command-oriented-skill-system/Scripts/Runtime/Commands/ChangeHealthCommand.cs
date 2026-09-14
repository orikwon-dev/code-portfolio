using SkillSystem.Domain.Common;

namespace SkillSystem.Runtime.Commands
{
    // 나중에 스킬 효과로 인해 대미지가 부여됐을 때 실행되는 커맨드로 당장은 쓰이진 않을 예정
    public class ChangeHealthCommand : CombatCommand
    {
        public ChangeHealthCommand(
            long sequence,
            EntityId ownerId,
            EntityId targetId,
            int delta,
            string reason) : base(sequence, ownerId)
        {
            TargetId = targetId;
            Delta = delta;
            Reason = reason;
        }

        public EntityId TargetId { get; }
        public int Delta { get; }
        public string Reason { get; }
    }
}