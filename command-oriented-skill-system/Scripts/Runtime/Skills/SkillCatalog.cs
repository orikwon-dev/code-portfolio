using System;
using System.Collections.Generic;
using SkillSystem.Domain.Definitions;

namespace SkillSystem.Runtime.Skills
{
    public sealed class SkillCatalog : ISkillCatalog
    {
        private readonly Dictionary<string, SkillDefinition> _definitions;

        public SkillCatalog(IEnumerable<SkillDefinition> definitions)
        {
            var map = new Dictionary<string, SkillDefinition>
                (StringComparer.Ordinal);

            foreach (var definition in definitions)
            {
                if (string.IsNullOrWhiteSpace(definition.Id))
                    throw new InvalidOperationException("Skill ID is required.");

                ValidateDefinition(definition);

                if (map.ContainsKey(definition.Id))
                    throw new InvalidOperationException($"Duplicate skill ID: {definition.Id}");
                map.Add(definition.Id, definition);
            }

            _definitions = map;
        }

        // 결국 인터페이스에 의해 외부에 노출되어 사용되는 녀석은 이거다.
        // 스킬 아이디로 스킬의 정적 데이터를 조회하는 동작
        public SkillDefinition Find(string skillId)
        {
            return _definitions.TryGetValue(skillId, out SkillDefinition definition)
                ? definition
                : null;
        }
        
        // 검증용 메서드들
        private static void ValidateDefinition(SkillDefinition definition)
        {
            if (definition.CooldownSeconds < 0 ||
                definition.ResourceCost < 0 ||
                definition.Targeting.MaxRange < 0)
            {
                throw new InvalidOperationException($"Invalid values for {definition.Id}");
            }

            ValidateSteps(definition.Id, definition.Targeting, definition.Steps);
            
            // 초기 구현에서는 스킬의 바리에이션을 사용하진 않겠지만, 검증은 해두도록 한다.
            foreach (var variant in definition.Variants)
            {
                ValidateSteps(definition.Id, definition.Targeting, variant.Steps);
            }
        }

        private static void ValidateSteps(
            string skillId,
            TargetingDefinition targeting,
            IReadOnlyList<SkillStepDefinition> steps)
        {
            if(steps.Count == 0)
                throw new InvalidOperationException($"Skill {skillId} has no steps.");

            var hasAreaStep = false;
            foreach (var step in steps)
            {
                ValidateStep(skillId, step);
                if (step.Kind == SkillStepKind.Area)
                    hasAreaStep = true;
            }

            // 특정 지점을 타게팅하는 스킬의 경우 Area 스텝이 없으면 동작하지 않음
            if (targeting.Mode == TargetMode.Point && !hasAreaStep)
                throw new InvalidOperationException($"Point skill required an area step: {skillId}");
            
            // 반대로 위치 타게팅이 아닌 경우 Area 스텝이 있으면 안됨 
            if(targeting.Mode != TargetMode.Point && hasAreaStep)
                throw new InvalidOperationException($"Area step requires point targeting: {skillId}");
        }

        // 단일 스텝 검증하는 동작. 각 타입에 맞게 제대로 값이 정의되었는지 검증한다.
        private static void ValidateStep(string skillId, SkillStepDefinition step)
        {
            if(step.DurationSeconds <0 )
                throw new InvalidOperationException($"Negative step Duration: {skillId}");
            
            if(step.Kind == SkillStepKind.Projectile && step.ProjectileSpeed <= 0)
                throw new InvalidOperationException($"Invalid projectile speed: {skillId}");
            
            if(step.Kind == SkillStepKind.Area && step.Radius <= 0)
                throw new InvalidOperationException($"Invalid area radius: {skillId}");

            foreach (var effect in step.Effects)
            {
                if((effect.Kind == EffectKind.Damage 
                    || effect.Kind == EffectKind.Heal) && effect.Amount <= 0)
                    throw new InvalidOperationException($"Invalid effect amount: {skillId}");

                // 이번 작업에서는 버프를 따로 구현할 계획은 없지만, 버프가 있다면 이렇게 검증을 할 것이다.
                if (effect.Kind == EffectKind.AddBuff &&
                    (string.IsNullOrWhiteSpace(effect.BuffId) ||
                     effect.DurationSeconds <= 0))
                {
                    throw new InvalidOperationException($"Invalid effect buff: {skillId}");
                }
            }
        }
    }
}