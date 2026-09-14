using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SkillSystem.Domain.Definitions
{
    public sealed class SkillDefinition
    {
        public SkillDefinition(
            string id,
            SkillUseType useType,
            float cooldownSeconds,
            int resourceCost,
            TargetingDefinition targeting,
            IEnumerable<SkillVariantDefinition> variants,
            IEnumerable<SkillStepDefinition> steps)
        {
            Id = id;
            UseType = useType;
            CooldownSeconds = cooldownSeconds;
            ResourceCost = resourceCost;
            Targeting = targeting;
            Variants = Array.AsReadOnly(variants.ToArray());
            Steps = Array.AsReadOnly(steps.ToArray());
        }
        
        public string Id { get; }
        public SkillUseType UseType { get; }
        public float CooldownSeconds { get; }
        public int ResourceCost { get; }
        public TargetingDefinition Targeting { get; }
        public ReadOnlyCollection<SkillVariantDefinition> Variants { get; }
        public ReadOnlyCollection<SkillStepDefinition> Steps { get; }
    }
    
    public sealed class TargetingDefinition
    {
        public TargetingDefinition(
            TargetMode mode,
            TargetRelation relation,
            float maxRange,
            bool requireAliveTarget = true)
        {
            Mode = mode;
            Relation = relation;
            MaxRange = maxRange;
            RequireAliveTarget = requireAliveTarget;
        }
        
        public TargetMode Mode { get; }
        public TargetRelation Relation { get; }
        public float MaxRange { get; }
        public bool RequireAliveTarget { get; }
    }

    public sealed class SkillVariantDefinition
    {
        public SkillVariantDefinition(
            int priority,
            IVariantCondition condition,
            IEnumerable<SkillStepDefinition> steps)
        {
            Priority = priority;
            Condition = condition;
            Steps = Array.AsReadOnly(steps.ToArray());
        }

        public int Priority { get; }
        public IVariantCondition Condition { get; }
        public ReadOnlyCollection<SkillStepDefinition> Steps { get; }
    }

    public interface IVariantCondition
    {
        bool Matches(SkillVariantContext context);
    }

    public sealed class SkillVariantContext
    {
        public SkillVariantContext(float healthRatio)
        {
            HealthRatio = healthRatio;
        }
        
        public float HealthRatio { get; }
    }
    
    public sealed class SkillStepDefinition
    {
        public SkillStepDefinition(
            SkillStepKind kind,
            float durationSeconds,
            float projectileSpeed,
            float radius,
            IEnumerable<EffectDefinition> effects)
        {
           Kind = kind;
           DurationSeconds = durationSeconds;
           ProjectileSpeed = projectileSpeed;
           Radius = radius;
           Effects = Array.AsReadOnly(effects.ToArray());
        }
        
        public SkillStepKind Kind { get; }
        public float DurationSeconds { get; }
        public float ProjectileSpeed { get; }
        public float Radius { get; }
        public ReadOnlyCollection<EffectDefinition> Effects { get; }
    }

    public sealed class EffectDefinition
    {
        public EffectDefinition(
            EffectKind kind,
            int amount,
            string buffId = null,
            float durationSeconds = 0f)
        {
            Kind = kind;
            Amount = amount;
            BuffId = buffId;
            DurationSeconds = durationSeconds;
        }
        
        public EffectKind Kind { get; }
        public int Amount { get; }
        public string BuffId { get; }
        public float DurationSeconds { get; }
    }
}