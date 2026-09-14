using System;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Skills;

public static class SkillFixtures
{
    public static SkillCatalog CreateCatalog()
    {
        return new SkillCatalog(
            new[]
            {
                CreateBasicStrike(),
                CreateFireball(),
                CreateLightning()
            });
    }

    public static SkillDefinition CreateBasicStrike()
    {
        return new SkillDefinition(
            "basic-strike",
            SkillUseType.Default,
            1f,
            0,
            new TargetingDefinition(
                TargetMode.Unit,
                TargetRelation.Enemy,
                2f),
            Array.Empty<SkillVariantDefinition>(),
            new[]
            {
                Step(
                    SkillStepKind.Instant,
                    0f,
                    0f,
                    0f,
                    Damage(10))
            });
    }

    public static SkillDefinition CreateFireball()
    {
        return new SkillDefinition(
            "fireball",
            SkillUseType.Active,
            3f,
            20,
            new TargetingDefinition(
                TargetMode.Unit,
                TargetRelation.Enemy,
                8f),
            Array.Empty<SkillVariantDefinition>(),
            new[]
            {
                Step(
                    SkillStepKind.Cast,
                    0.25f,
                    0f,
                    0f),

                Step(
                    SkillStepKind.Projectile,
                    0f,
                    12f,
                    0f,
                    Damage(35),
                    new EffectDefinition(
                        EffectKind.AddBuff,
                        0,
                        "burn",
                        3f))
            });
    }

    public static SkillDefinition CreateLightning()
    {
        return new SkillDefinition(
            "lightning",
            SkillUseType.Active,
            5f,
            30,
            new TargetingDefinition(
                TargetMode.Point,
                TargetRelation.Enemy,
                10f),
            Array.Empty<SkillVariantDefinition>(),
            new[]
            {
                Step(
                    SkillStepKind.Cast,
                    0.2f,
                    0f,
                    0f),

                Step(
                    SkillStepKind.Area,
                    0f,
                    0f,
                    3f,
                    Damage(42))
            });
    }

    private static SkillStepDefinition Step(
        SkillStepKind kind,
        float duration,
        float speed,
        float radius,
        params EffectDefinition[] effects)
    {
        return new SkillStepDefinition(
            kind,
            duration,
            speed,
            radius,
            effects);
    }

    private static EffectDefinition Damage(int amount)
    {
        return new EffectDefinition(
            EffectKind.Damage,
            amount);
    }
}