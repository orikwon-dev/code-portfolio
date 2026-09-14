using System;
using System.Collections.Generic;
using System.Linq;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Targeting;
using UnityEngine;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Execution
{
    public sealed class SkillDeliveryService : ISkillDeliveryFactory
    {
        private readonly List<ISkillDelivery> _active = new();
        
        public ISkillDelivery Create(SkillStepKind kind)
        {
            ISkillDelivery delivery;
            switch (kind)
            {
                case SkillStepKind.Projectile:
                    delivery = new TimedProjectileDelivery();
                    break;
                case SkillStepKind.Area:
                    delivery = new SnapshotAreaDelivery();
                    break;
                default:
                    throw new NotSupportedException(kind.ToString());
            }
            
            _active.Add(delivery);
            return delivery;
        }

        public void Tick(float deltaTime)
        {
            foreach (var delivery in _active.ToArray())
            {
                delivery.Tick(deltaTime);
            }
            
            _active.RemoveAll(delivery => delivery.IsComplete);
        }

        public void CancelByCaster(EntityId casterId)
        {
            foreach (var delivery in _active.ToArray())
            {
                delivery.CancelByCaster(casterId);
            }
            
            _active.RemoveAll(delivery => delivery.IsComplete);
        }
        
        // 목표물과의 거리, 투사체의 속도를 이용해 시간이 경과되면 타격 체크를 하는 일종의 논리적인 투사체다
        // 실제 스프라이트가 눈에 보이는 투사체는 아니다.
        private sealed class TimedProjectileDelivery : ISkillDelivery
        {
            private SkillDeliveryRequest _request;
            private float _elapsed;
            public bool IsComplete { get; private set; }
            
            public void Start(SkillDeliveryRequest request)
            {
                _request = request;
                _elapsed = 0;
            }

            public void Tick(float deltaTime)
            {
                if (IsComplete || _request == null)
                    return;
                
                _elapsed += deltaTime;

                var distance = Vector2.Distance(
                    _request.Caster.Position,
                    _request.Target.Point);

                var travelTime = distance / _request.Step.ProjectileSpeed;
                
                if(_elapsed < travelTime)
                    return;

                if (_request.Target.UnitId.HasValue)
                {
                    _request.OnHitAction(new SkillDeliveryHit(_request.Target));
                }

                IsComplete = true;
            }

            public void CancelByCaster(EntityId casterId)
            {
                if (_request != null &&
                    _request.Caster.Id == casterId)
                {
                    IsComplete = true;
                }
            }
        }
        
        private sealed class SnapshotAreaDelivery : ISkillDelivery
        {
            public bool IsComplete { get; private set; }
            
            public void Start(SkillDeliveryRequest request)
            {
                var targetIds =
                    request.Target.AreaTargetIds.Distinct();

                foreach (var targetId in targetIds)
                {
                    var target = new TargetData(
                        targetId,
                        request.Target.Point,
                        request.Target.Facing,
                        Array.Empty<EntityId>());
                    
                    request.OnHitAction(new SkillDeliveryHit(target));
                }
                
                IsComplete = true;
            }

            public void Tick(float deltaTime) {}

            public void CancelByCaster(EntityId casterId) {}
        }
    }
}