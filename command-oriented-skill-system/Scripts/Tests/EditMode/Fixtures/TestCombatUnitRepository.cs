using System.Collections.Generic;
using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Skills;

public sealed class TestCombatUnitRepository : ICombatUnitRepository
{
    private readonly Dictionary<EntityId, ICombatUnit> _units = new();
    
    public IEnumerable<ICombatUnit> All => _units.Values;

    public void Add(ICombatUnit unit)
    {
        _units.Add(unit.Id, unit);
    }
    
    public ICombatUnit Find(EntityId id)
    {
        ICombatUnit unit;
        return  _units.TryGetValue(id, out unit) ? unit : null;
    }
}