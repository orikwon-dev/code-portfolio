using System.Collections.Generic;
using SkillSystem.Domain.Common;

namespace SkillSystem.Runtime.Skills
{
    public interface ICombatUnitRepository
    {
        ICombatUnit Find(EntityId id);
        IEnumerable<ICombatUnit> All { get; }
    }
}