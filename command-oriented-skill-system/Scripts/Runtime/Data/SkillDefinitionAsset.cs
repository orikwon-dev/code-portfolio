using System;
using System.Linq;
using UnityEngine;
using SkillSystem.Domain.Definitions;

namespace SkillSystem.Runtime.Data
{
    [CreateAssetMenu(menuName = "Skill System/Skill")]
    public sealed class SkillDefinitionAsset : ScriptableObject
    {
        public string id = string.Empty;
        public SkillUseType useType = SkillUseType.Active;
        public float cooldownSeconds;
        public int resourceCost; // 마나 사용량
        public TargetMode targetMode;
        public TargetRelation targetRelation;
        public float maxRange;
        public SkillStepAsset[] steps = Array.Empty<SkillStepAsset>();

        public SkillDefinition ToDomain()
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new InvalidOperationException("Skill ID is required.");

            if (cooldownSeconds < 0 || resourceCost < 0 || maxRange < 0)
                throw new InvalidOperationException($"Invalid values for {id}.");

            return new SkillDefinition(
                id,
                useType,
                cooldownSeconds,
                resourceCost,
                new TargetingDefinition(
                    targetMode,
                    targetRelation,
                    maxRange),
                Array.Empty<SkillVariantDefinition>(), // 아직 바리에이션까진 고려하지 않는다.
                steps.Select(step => step.ToDomain()).ToArray());
        }
    }

    [Serializable]
    public sealed class SkillStepAsset
    {
        public SkillStepKind kind;
        public float durationSeconds;
        public float projectileSpeed;
        public float radius;
        public EffectDefinitionAsset[] effects = Array.Empty<EffectDefinitionAsset>();

        public SkillStepDefinition ToDomain()
        {
            if (durationSeconds < 0)
                throw new InvalidOperationException("Step duration cannot be negative.");

            if (kind == SkillStepKind.Projectile && projectileSpeed <= 0)
                throw new InvalidOperationException("Projectile speed must be positive.");

            if (kind == SkillStepKind.Area && radius <= 0)
                throw new InvalidOperationException("Area radius must be positive.");

            return new SkillStepDefinition(
                kind,
                durationSeconds,
                projectileSpeed,
                radius,
                effects.Select(effect => effect.ToDomain()).ToArray());
        }
    }
    
    [Serializable]
    public sealed class EffectDefinitionAsset
    {
        public EffectKind kind;
        public int amount;
        public string buffId = string.Empty;
        public float durationSeconds;

        public EffectDefinition ToDomain()
        {
            if (kind == EffectKind.AddBuff &&
                (string.IsNullOrWhiteSpace(buffId) || durationSeconds <= 0))
            {
                throw new InvalidOperationException(
                    "AddBuff requires an ID and positive duration.");
            }

            return new EffectDefinition(
                kind,
                amount,
                buffId,
                durationSeconds);
        }
    }
}