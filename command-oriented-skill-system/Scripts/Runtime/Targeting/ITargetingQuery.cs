using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Units;

namespace SkillSystem.Runtime.Targeting
{
    // 타겟을 찾는 계약
    public interface ITargetingQuery
    {
        TargetQueryResult Resolve(
            TargetingDefinition definition,
            float areaRadius,
            UnitSnapshot caster,
            TargetRequest request, // 타겟을 어떻게 선정할지에 대한 데이터
            WorldSnapshot world    // 쿼리 시점에 월드에 있는 유닛들의 스냅샷들
            );
    }
}