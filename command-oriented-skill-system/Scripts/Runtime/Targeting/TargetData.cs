using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Targeting
{
    // 실제 타게팅 검사가 끝난 뒤 확정된 결과
    public sealed class TargetData
    {
        public TargetData(
            EntityId? unitId,
            Vector2 point,
            Vector2 facing,
            IEnumerable<EntityId> areaTargetIds)
        {
            UnitId = unitId;
            Point = point;
            Facing = facing;
            AreaTargetIds = Array.AsReadOnly(areaTargetIds.Distinct().ToArray());
        }
        
        public EntityId? UnitId { get; }
        public Vector2 Point { get; }
        public Vector2 Facing { get; }
        
        // 광역 타게팅인 경우
        public ReadOnlyCollection<EntityId> AreaTargetIds { get; }
    }
}