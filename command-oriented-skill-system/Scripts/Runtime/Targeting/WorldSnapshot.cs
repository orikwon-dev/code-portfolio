using System.Collections.Generic;
using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Units;

namespace SkillSystem.Runtime.Targeting
{
    // 타겟을 쿼리하기 전, 전투 월드의 유닛들을 판단하기 위한 스냅샷 데이터
    public sealed class WorldSnapshot
    {
        public WorldSnapshot(
            IReadOnlyDictionary<EntityId, UnitSnapshot> units)
        {
            Units = units;
        }
        
        public IReadOnlyDictionary<EntityId, UnitSnapshot> Units { get; }
    }
}