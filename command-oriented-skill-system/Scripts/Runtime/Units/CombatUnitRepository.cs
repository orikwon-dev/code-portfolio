using System;
using System.Collections.Generic;
using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Skills;

namespace SkillSystem.Runtime.Units
{
    public sealed class CombatUnitRepository : ICombatUnitRepository
    {
        private readonly Dictionary<EntityId, ICombatUnit> _units = new();

        public IEnumerable<ICombatUnit> All
        {
            get{return _units.Values;}
        }

        public void Add(ICombatUnit unit)
        {
            if(_units.ContainsKey(unit.Id))
                throw new InvalidOperationException(
                    $"Duplicate unit ID: {unit.Id}");
            
            _units.Add(unit.Id, unit);
        }
        
        public ICombatUnit Find(EntityId id)
        {
            ICombatUnit unit;
            return _units.TryGetValue(id, out unit) ? unit : null;
        }
    }
}