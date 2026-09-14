using System.Linq;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Commands;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;
using UnityEngine;
using EntityId = SkillSystem.Domain.Common.EntityId;

// 테스트를 위해 구축한 가상의 세계
public sealed class CombatTestWorld
{
    public CombatTestWorld()
    {
        SkillController = new SkillController(
            Units,
            Catalog,
            new SimpleTargetFinder(),
            new DefaultSkillVariantSelector(),
            Sequence,
            Commands,
            MoveToCast,
            Clock);
    }

    public ManualClock Clock { get; }
        = new ManualClock();

    public TestCombatUnitRepository Units { get; }
        = new TestCombatUnitRepository();

    public CombatCommandQueue Commands { get; }
        = new CombatCommandQueue();

    public TestMoveToCastController MoveToCast { get; }
        = new TestMoveToCastController();

    public SkillCatalog Catalog { get; }
        = SkillFixtures.CreateCatalog();

    public CombatSequence Sequence { get; }
        = new CombatSequence();

    public SkillController SkillController { get; }

    public TestCombatUnit AddUnit(
        long id,
        CombatTeam team,
        Vector2 position,
        int maximumHealth = 100,
        int resource = 100,
        params string[] skillIds)
    {
        var unit = new TestCombatUnit(
            new EntityId(id),
            team,
            position,
            skillIds,
            maximumHealth,
            resource);

        Units.Add(unit);

        return unit;
    }

    public WorldSnapshot Snapshot()
    {
        var map = Units.All.ToDictionary(
            unit => unit.Id,
            unit => unit.Snapshot);

        return new WorldSnapshot(map);
    }
}