using System;
using UnityEngine;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Movement
{
    public interface IUnitMovementAdapter
    {
        void MoveTo(
            EntityId unitId,
            long moveId,
            Vector2 destination,
            Action<EntityId, long> onReached,
            Action<EntityId, long> onFailed);
        
        void Stop(EntityId unitId, long moveId);
    }
}