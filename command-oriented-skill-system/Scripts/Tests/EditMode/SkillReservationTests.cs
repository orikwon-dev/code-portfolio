using NUnit.Framework;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;
using UnityEngine;

public sealed class SkillReservationTests
{
    [Test]
    public void TwoSkillRequestedSameTime()
    {
        var world = new CombatTestWorld();

        var hero = world.AddUnit(
            1001,
            CombatTeam.Player,
            Vector2.zero,
            skillIds: new[] { "fireball", "lightning" });

        var enemy = world.AddUnit(
            1002,
            CombatTeam.Enemy,
            new Vector2(3.0f, 0.0f));

        var request_fireball =
            new SkillRequest(
                hero.Id, "fireball",
                new UnitTargetRequest(enemy.Id),
                SkillRequestSource.Player);
        
        var request_lightning =
            new SkillRequest(
                hero.Id, "lightning",
                new PointTargetRequest(new Vector2(2.0f,0.0f),Vector2.zero),
                SkillRequestSource.Player);
        
        var first = 
            world.SkillController.TryRequest(request_fireball, world.Snapshot());
        
        var second =
            world.SkillController.TryRequest(request_lightning, world.Snapshot());
        
        Assert.That(first.Outcome,
            Is.EqualTo(SkillRequestOutcome.Queued));
        
        Assert.That(second.Outcome,
            Is.EqualTo(SkillRequestOutcome.Rejected));
        
        Assert.That(second.RejectReason,
            Is.EqualTo(SkillRejectReason.AlreadyReserved));
    }
}