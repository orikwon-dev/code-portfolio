using UnityEngine;
using System;
using System.Collections.Generic;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;
using SkillSystem.Runtime.Units;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Movement
{
    public class MoveToCastController : IMoveToCastController
    {
        private sealed class ActiveMove
        {
            public ActiveMove(long id, MoveToCastRequest request)
            {
                Id = id;
                Request = request;
            }
            
            public long Id { get; }
            public MoveToCastRequest Request { get; }
        }

        private readonly ICombatUnitRepository _units;
        private readonly Func<WorldSnapshot> _world;
        private readonly IUnitMovementAdapter _movement;

        private readonly Dictionary<EntityId, ActiveMove> _active = new();
        
        private SkillController _skillController;
        private long _nextMoveId;

        public MoveToCastController(
            ICombatUnitRepository units,
            Func<WorldSnapshot> world,
            IUnitMovementAdapter movement)
        {
            _units = units;
            _world = world;
            _movement = movement;
        }

        public void SetSkillController(SkillController skillController)
        {
            _skillController = skillController;
        }
        
        public long Begin(ICombatUnit caster, MoveToCastRequest request)
        {
            ActiveMove previous;
            if (_active.TryGetValue(caster.Id, out previous))
            {
                if (ReferenceEquals(
                        previous.Request.OriginalRequest,
                        request.OriginalRequest))
                {
                    return previous.Id;
                }
            }
            
            Cancel(caster.Id);

            if (caster.StateMachine.Current != UnitActionState.MovingToCast &&
                !caster.StateMachine.TryTransition(UnitActionState.MovingToCast))
            {
                return 0;
            }
            
            var moveId = ++_nextMoveId;
            _active.Add(caster.Id, new ActiveMove(moveId, request));
            
            _movement.MoveTo(
                caster.Id,
                moveId,
                CalculateDestination(caster, request),
                NotifyReached,
                NotifyFailed);
            
            return moveId;
        }

        public void NotifyReached(EntityId casterId, long moveId)
        {
            ActiveMove active;
            
            if(!_active.TryGetValue(casterId, out active))
                return;
            
            if(active.Id != moveId)
                return;

            _active.Remove(casterId);
            
            var caster = _units.Find(casterId);
            if (caster == null || _skillController == null)
                return;

            // 스킬 시전 위치에 도착하면 원래 시전하려 했던 스킬을 시전한다.
            var result = _skillController.TryRequest(
                active.Request.OriginalRequest,
                _world());

            if (result.Outcome == SkillRequestOutcome.Rejected)
            {
                caster.StateMachine.TryTransition(UnitActionState.Idle);
            }
        }

        public void NotifyFailed(EntityId casterId, long moveId)
        {
            ActiveMove active;
            if (!_active.TryGetValue(casterId, out active))
                return;

            if (active.Id != moveId)
                return;
            
            _active.Remove(casterId);
            var caster = _units.Find(casterId);
            if (caster != null)
            {
                caster.StateMachine.TryTransition(UnitActionState.Idle);
            }
        }
        
        public void Cancel(EntityId casterId)
        {
            ActiveMove active;

            if (!_active.TryGetValue(casterId, out active))
                return;
            
            _active.Remove(casterId);
            _movement.Stop(casterId, active.Id);
        }

        private static Vector2 CalculateDestination(ICombatUnit caster, MoveToCastRequest request)
        {
            var from = caster.Snapshot.Position;
            var to = request.TargetAtRequest.Point;
            var offset = to - from;
            var distance = offset.magnitude;
            
            if (distance <= request.DesiredRange || distance <= 0.001f)
            {
                return from;
            }
            
            // 시전 가능 거리만큼 떨어지는 정도를 목적지로 설정함
            return to - offset.normalized * request.DesiredRange;
        }
    }
}