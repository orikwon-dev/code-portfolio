using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using SkillSystem.Domain.Common;
using UnityEngine;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Targeting
{
    // 플레이어나 AI 가 어떻게 타겟을 고르고 싶은지를 정의한 구조
    public abstract class TargetRequest { }

    public sealed class AutoTargetRequest : TargetRequest { }

    // 특정 유닛을 타게팅할 때
    public sealed class UnitTargetRequest : TargetRequest
    {
        public UnitTargetRequest(EntityId targetId)
        {
            TargetId = targetId;
        }

        public EntityId TargetId { get; }
    }

    // 특정 지점(방향)을 타게팅 할 때
    public sealed class PointTargetRequest : TargetRequest
    {
        public PointTargetRequest(Vector2 point, Vector2 facing)
        {
            Point = point;
            Facing = facing;
        }
        
        public Vector2 Point { get; }
        public Vector2 Facing { get; }
    }
}