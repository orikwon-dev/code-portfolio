using System;
using SkillSystem.Runtime.Bootstrap;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;
using SkillSystem.Runtime.Units;
using UnityEngine;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.AI
{
    // 간단한 적 AI
    public class AutoSkillBehaviour : MonoBehaviour
    {
        [SerializeField] private SkillSystemBootstrap _root;
        [SerializeField] private long _casterId;
        [SerializeField] private float _decisionInterval;

        private float _nextDecisionAt;

        private void Update()
        {
            if (UnityEngine.Time.time < _nextDecisionAt)
            {
                return;
            }
            
            _nextDecisionAt = UnityEngine.Time.time + _decisionInterval;

            var world = CombatWorldSnapshot.Create(_root.Units);
            var request = new SkillRequest(
                new EntityId(_casterId),
                "basic-strike",
                new AutoTargetRequest(),
                SkillRequestSource.Auto);
            
            _root.Skills.TryRequest(request, world);
        }
    }
}