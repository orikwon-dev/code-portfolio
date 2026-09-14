using System;
using UnityEngine;
using SkillSystem.Domain.Common;
using SkillSystem.Domain.Definitions;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Units
{
    public sealed class UnitActor : MonoBehaviour
    {
        [SerializeField] private long _entityId;
        [SerializeField] private int _maximumHealth = 100;
        [SerializeField] private int _initialResource = 100;
        [SerializeField] private CombatTeam _team;
        [SerializeField] private string[] _skillIds =  Array.Empty<string>();
        
        private UnitActionState _lastState;
        private int _lastHealth;

        public CombatUnit CombatUnit { get; private set; } = null!;

        public EntityId ConfiguredEntityId
        {
            get { return new EntityId(_entityId); }
        }

        public CombatUnit CreateCombatUnit()
        {
            return new CombatUnit(
                ConfiguredEntityId,
                _team,
                GetCurrentPosition,
                _skillIds,
                _maximumHealth,
                _initialResource);
        }

        public void Initialize(CombatUnit combatUnit)
        {
            CombatUnit = combatUnit;
            _lastState = combatUnit.StateMachine.Current;
            _lastHealth = combatUnit.Health.Current;
        }

        public void SyncPresentation()
        {
            var state = CombatUnit.StateMachine.Current;
            if (state != _lastState)
            {
                switch (state)
                {
                    case UnitActionState.Casting:
                        PlayCast();
                        break;
                    case UnitActionState.Attacking:
                        PlayAttacking();
                        break;
                    case UnitActionState.Dead:
                        PlayDeath();
                        break;
                }
                
                _lastState = state;
            }
            
            var health = CombatUnit.Health.Current;
            if (health < _lastHealth)
            {
                PlayHit();                
            }
            
            _lastHealth = health;
        }

        private Vector2 GetCurrentPosition()
        {
            return new Vector2(transform.position.x, transform.position.y);
        }
        
        // 나중에 애니에이션이나 VFX 를 재생하기
        private void PlayCast() { }
        private void PlayAttacking() { }
        private void PlayDeath() { }
        private void PlayHit() { }
    }
}