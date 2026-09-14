using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Combat;
using SkillSystem.Runtime.Skills;
using UnityEngine;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Units
{
    public sealed class CombatUnit 
        : ICombatUnit, ICombatStatusOwner
    {
        private readonly Dictionary<string, SkillRuntime> _skills;
        private readonly Func<Vector2> _position;
        private readonly CombatTeam _team;
        
        public CombatUnit(
            EntityId id,
            CombatTeam team,
            Func<Vector2> position,
            IEnumerable<string> skillIds,
            int maximumHealth,
            int initalResource)
        {
            Id = id;
            _team = team;
            _position = position;

            _skills = skillIds.ToDictionary(
                skillId => skillId,
                skillId => new SkillRuntime(skillId));
            
            Health = new HealthComponent(id, maximumHealth);
            ResourcePool = new ResourcePool(initalResource, initalResource);
            StateMachine = new UnitStateMachine(
                UnitActionState.Idle,
                new UnitStateTransitionTable());
            Buffs = new BuffComponent();
            ActionGate = new ActionReservationGate();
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
                var canUseSkills =
                    StateMachine.Current != UnitActionState.CrowdControlled &&
                    StateMachine.Current != UnitActionState.Dead;

                return new UnitSnapshot(
                    Id,
                    _team,
                    _position(),
                    Health.Current,
                    Health.Maximum,
                    StateMachine.Current,
                    !Health.IsDead,
                    canUseSkills);
            }
        }

        public SkillRuntime GetSkillRuntime(string skillId)
        {
            SkillRuntime runtime;
            return _skills.TryGetValue(skillId, out runtime) ? runtime : null;
        }
    }
}