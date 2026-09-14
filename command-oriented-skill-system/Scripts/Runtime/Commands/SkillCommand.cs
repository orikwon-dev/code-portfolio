using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Combat;
using SkillSystem.Runtime.Targeting;

namespace SkillSystem.Runtime.Commands
{
    public sealed class SkillCommand : CombatCommand
    {
        public SkillCommand(
            long sequence,
            EntityId ownerId,
            string skillId,
            int variantIndex,
            TargetData targetData,
            SkillReservation reservation)
            : base(sequence, ownerId)
        {
            SkillId = skillId;
            VariantIndex = variantIndex;
            TargetData = targetData;
            Reservation = reservation;
        }

        public string SkillId { get; }
        public int VariantIndex { get; }
        public TargetData TargetData { get; }
        
        // 커맨드 안에 스킬 예약 정보가 담겨있다.
        // 나중에 이 커맨드를 꺼냈을 때 실행 가능하면 Commit, 불가하면 Release 처리를 할 수 있다.
        public SkillReservation Reservation { get; }
    }
}