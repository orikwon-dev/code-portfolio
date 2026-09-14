using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SkillSystem.Domain.Common;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Combat;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Units;
using EntityId = SkillSystem.Domain.Common.EntityId;

public sealed class TestCombatUnit : ICombatUnit, ICombatStatusOwner
{
    private readonly Dictionary<string, SkillRuntime> _skills;
    private Vector2 _position;
    private readonly CombatTeam _team;

    public TestCombatUnit(
        EntityId id,
        CombatTeam team,
        Vector2 position,
        IEnumerable<string> skillIds,
        int health,
        int resource)
    {
        Id = id;
        _team = team;
        _position = position;
        _skills = skillIds.ToDictionary(
            skillId => skillId,
            skillId => new SkillRuntime(skillId));
        
        Health = new HealthComponent(id, health);
        Buffs = new BuffComponent();
        ResourcePool = new ResourcePool(resource, resource);
        ActionGate = new ActionReservationGate();
        StateMachine = new UnitStateMachine(UnitActionState.Idle, new UnitStateTransitionTable());
    }
    
    public EntityId Id { get; }
    public HealthComponent Health { get; }
    public BuffComponent Buffs { get; }
    public ResourcePool ResourcePool { get; }
    public ActionReservationGate ActionGate { get; }
    public UnitStateMachine StateMachine { get; }
    public UnitSnapshot Snapshot
    {
        get
        {
            var canUseSkills = StateMachine.Current != UnitActionState.CrowdControlled &&
                               StateMachine.Current != UnitActionState.Dead;

            return new UnitSnapshot(
                Id,
                _team,
                _position,
                Health.Current,
                Health.Maximum,
                StateMachine.Current,
                !Health.IsDead, canUseSkills);
        }
    }

    public void SetPosition(Vector2 position)
    {
        _position = position;
    }
    
    public SkillRuntime GetSkillRuntime(string skillId)
    {
        SkillRuntime runtime;
        return _skills.TryGetValue(skillId, out runtime) ? runtime : null;
    }
}