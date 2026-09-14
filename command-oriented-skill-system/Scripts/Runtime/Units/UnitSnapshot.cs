using UnityEngine;
using SkillSystem.Domain.Common;
using SkillSystem.Domain.Definitions;

// TODO: 유니티에도 같은 이름을 쓰는 녀석이 있는데, 나중에 명칭을 바꿀 필요가 있을 것 같다.
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Units
{
    // 스킬 판단에 쓰이기 위한 유닛의 순간적인 정보
    // 실제 GameObject 나 Monobehaviour 를 넘기지 않기 위해 만든 스냅샷 정보(읽기 전용)
    public sealed class UnitSnapshot
    {
        public UnitSnapshot(
            EntityId id,
            CombatTeam team,
            Vector2 pos,
            float health,
            float maxHealth,
            UnitActionState actionState,
            bool isAlive,
            bool canUseSkills)
        {
            Id = id;
            Team = team;
            Position = pos;
            Health = health;
            MaxHealth = maxHealth;
            ActionState = actionState;
            IsAlive = isAlive;
            CanUseSkills = canUseSkills;
        }

        public EntityId Id { get; }
        public CombatTeam Team { get; }
        public Vector2 Position { get; }
        public float Health { get; }
        public float MaxHealth { get; }
        public UnitActionState ActionState { get; }
        public bool IsAlive { get; }
        public bool CanUseSkills { get; }
    }
}