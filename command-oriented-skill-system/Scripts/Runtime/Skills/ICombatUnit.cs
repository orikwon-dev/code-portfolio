using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Combat;
using SkillSystem.Runtime.Units;

namespace SkillSystem.Runtime.Skills
{
    // 스킬 컨트롤러가 알아야 할 유닛 정보
    public interface ICombatUnit
    {
        EntityId Id { get; }
        UnitSnapshot Snapshot { get; }
        UnitStateMachine StateMachine { get; }
        ResourcePool ResourcePool { get; }
        ActionReservationGate ActionGate { get; }
        SkillRuntime GetSkillRuntime(string skillId);
    }
}