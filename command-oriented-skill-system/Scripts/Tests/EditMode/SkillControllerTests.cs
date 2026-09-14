using NUnit.Framework;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;
using UnityEngine;

public sealed class SkillControllerTests
{
    // (중요) 같은 스킬이 두 번 요청 됐을 때 어떻게 동작하는지 확인을 위한 테스트 코드 
    [Test]
    public void SameSkillRequestedTwice_OnlyOneReservationSucceeds()
    {
        var world = new CombatTestWorld();

        var hero = world.AddUnit(
            1, CombatTeam.Player, Vector2.zero, skillIds: new[] { "fireball" });

        var enemy = world.AddUnit(
            2, CombatTeam.Enemy, new Vector2(2f, 0));

        var request =
            new SkillRequest(
                hero.Id,
                "fireball",
                new UnitTargetRequest(enemy.Id),
                SkillRequestSource.Player);

        var first =
            world.SkillController.TryRequest(request, world.Snapshot());
        
        var second =
            world.SkillController.TryRequest(request, world.Snapshot());
        
        Assert.That(
            first.Outcome,
            Is.EqualTo(SkillRequestOutcome.Queued));
        
        Assert.That(
            second.RejectReason,
            Is.EqualTo(SkillRejectReason.AlreadyReserved));
        
        Assert.That(
            hero.ResourcePool.Reserved,
            Is.EqualTo(20));
    }
    
}