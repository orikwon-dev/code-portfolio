using System;
using System.Linq;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Units;
using UnityEngine;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Targeting
{
    // 입력된 타게팅 방식에 따라 타겟을 탐색하는 간단한(?) 구현체
    public sealed class SimpleTargetFinder : ITargetingQuery
    {
        public TargetQueryResult Resolve(
            TargetingDefinition definition,
            float areaRadius,
            UnitSnapshot caster,
            TargetRequest request,
            WorldSnapshot world)
        {
            if (definition.Mode == TargetMode.Point &&
                request is PointTargetRequest pointRequest)
            {
                return ResolvePoint(
                    definition,
                    areaRadius,
                    caster,
                    pointRequest,
                    world);
            }
            
            UnitSnapshot candidate = null;
            if (request is UnitTargetRequest unitRequest)
            {
                candidate = FindByID(unitRequest.TargetId, world);
            }
            else if (request is AutoTargetRequest)
            {
                candidate = FindNearest(
                    definition, caster, world);
            }

            if (candidate is null)
            {
                return InvalidTarget();
            }
            
            // 여기서부터는 타겟이 유효한 상태이고, 다른 조건을 조회하거나 계산함
            var isInRange =
                Vector2.Distance(
                    caster.Position,
                    candidate.Position) <= definition.MaxRange;

            var target = new TargetData(
                candidate.Id,
                candidate.Position,
                Vector2.zero,
                Array.Empty<EntityId>());

            return new TargetQueryResult(
                target,
                isInRange,
                null);
        }

        // 특정 포인트를 타게팅 했을 때의 처리 방식
        private static TargetQueryResult ResolvePoint(
            TargetingDefinition definition,
            float areaRadius,
            UnitSnapshot caster,
            PointTargetRequest request,
            WorldSnapshot world)
        {
            var isInRange =
                Vector2.Distance(
                    caster.Position,
                    request.Point) <= definition.MaxRange;

            var areaTargets = areaRadius <= 0f
                ? Array.Empty<EntityId>() // 범위가 0이라서 타겟에 걸릴게 없음
                : world.Units.Values
                    .Where(unit =>
                        (!definition.RequireAliveTarget ||
                         unit.IsAlive) &&
                        MatchesRelation(
                            definition.Relation,
                            caster, unit))
                    .Where(unit =>
                        Vector2.Distance(
                            unit.Position,
                            request.Point
                        ) <= areaRadius)
                    .Select(unit => unit.Id)
                    .ToArray();
            var target = new TargetData(
                null,
                request.Point,
                request.Facing,
                areaTargets);

            return new TargetQueryResult(
                target,
                isInRange,
                null);
        }

        // 가까운 타깃을 탐색
        private static UnitSnapshot FindNearest(
            TargetingDefinition definition,
            UnitSnapshot caster,
            WorldSnapshot world)
        {
            return world.Units.Values
                .Where(unit =>
                    (!definition.RequireAliveTarget || unit.IsAlive) &&
                    MatchesRelation(definition.Relation, caster, unit))
                .OrderBy(unit =>
                    (caster.Position - unit.Position).sqrMagnitude)
                .FirstOrDefault();
        }

        private static UnitSnapshot FindByID(
            EntityId id,
            WorldSnapshot world)
        {
            UnitSnapshot unit;
            return world.Units.TryGetValue(id, out unit)
                ? unit
                : null;
        }
        
        private static bool MatchesRelation(
            TargetRelation requested,
            UnitSnapshot caster,
            UnitSnapshot target)
        {
            switch (requested)
            {
                default: return false;
                case TargetRelation.Self:
                    return caster.Id == target.Id;

                case TargetRelation.Ally:
                    return caster.Team == target.Team;

                case TargetRelation.Enemy:
                    return caster.Team != target.Team;
            }
        }

        private static TargetQueryResult InvalidTarget()
        {
            return new TargetQueryResult(
                null, false, "InvalidTarget");
        }
    }
}