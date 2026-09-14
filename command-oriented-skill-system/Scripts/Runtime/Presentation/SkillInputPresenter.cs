using System;
using SkillSystem.Runtime.Bootstrap;
using UnityEngine;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;
using SkillSystem.Runtime.Units;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Presentation
{
    public sealed class SkillInputPresenter : MonoBehaviour
    {
        [SerializeField] private SkillSystemBootstrap _root;
        [SerializeField] private long casterId; // 스킬을 시전할 플레이어 캐릭터의 아이디

        public void RequestAutoAttack()
        {
            Submit("basic-strike", new AutoTargetRequest(), SkillRequestSource.Player);
        }

        public void RequestFireball(long selectedTargetId)
        {
            Submit("fireball",
                new UnitTargetRequest(new EntityId(selectedTargetId)), SkillRequestSource.Player);
        }

        public void RequestLightning(
            Vector2 point,
            Vector2 facing)
        {
            Submit("lightning",
                new PointTargetRequest(point, facing), SkillRequestSource.Player);
        }

        private void Submit(
            string skillId,
            TargetRequest target,
            SkillRequestSource source)
        {
            var world = CombatWorldSnapshot.Create(_root.Units);
            var request = new SkillRequest( new EntityId(casterId), skillId, target, source);

            var result = _root.Skills.TryRequest(request, world);
            
            // 로깅
            CombatTracePresenter.WriteRequest(skillId, result);
        }
    }
}