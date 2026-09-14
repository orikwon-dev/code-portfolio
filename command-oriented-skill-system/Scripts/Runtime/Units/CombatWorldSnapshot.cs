using System.Linq;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;

namespace SkillSystem.Runtime.Units
{
    public static class CombatWorldSnapshot
    {
        public static WorldSnapshot Create(ICombatUnitRepository units)
        {
            var map = units.All.ToDictionary(
                unit => unit.Id,
                unit => unit.Snapshot);
            
            return new WorldSnapshot(map);
        }
    }
}