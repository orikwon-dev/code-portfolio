using SkillSystem.Domain.Common;

namespace SkillSystem.Runtime.Commands
{
    public sealed class ApplyBuffCommand : CombatCommand
    {
        public ApplyBuffCommand(
            long sequence, 
            EntityId ownerId, 
            EntityId targetId,
            string buffId,
            float durationSeconds) : base(sequence, ownerId)
        {
            TargetId = targetId;
            BuffId = buffId;
            DurationSeconds = durationSeconds;
        }
        
        public EntityId TargetId { get; }
        public string BuffId { get; }
        public float DurationSeconds { get; }
    }
}