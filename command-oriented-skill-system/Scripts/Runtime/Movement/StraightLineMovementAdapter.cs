using System;
using System.Collections.Generic;
using SkillSystem.Runtime.Units;
using UnityEngine;
using EntityId = SkillSystem.Domain.Common.EntityId;

namespace SkillSystem.Runtime.Movement
{
    // 테스트를 위해 단순 직선 이동을 구현한 클래스
    // 길찾기나 회피 기동을 하지 않는다. 오로지 스킬 사용을 위해 목적지로 이동하는 목적으로 구현했다.
    public class StraightLineMovementAdapter 
        : MonoBehaviour, IUnitMovementAdapter
    {
        [SerializeField] private UnitActor[] _actors = Array.Empty<UnitActor>();
        [SerializeField] private float _moveSpeed = 4f;
        [SerializeField] private float _reachedDistance = 0.05f;

        private readonly Dictionary<EntityId, ActiveMovement> _active = new();
        private readonly Dictionary<EntityId, Transform> _transforms = new();

        private void Awake()
        {
            foreach (var actor in _actors)
            {
                var id = actor.ConfiguredEntityId;
                if(_transforms.ContainsKey(id))
                    throw new InvalidOperationException($"Duplicate movement actor ID: {id}");
                
                _transforms.Add(id, actor.transform);
            }
        }

        private void Update()
        {
            var unitIds = new List<EntityId>(_active.Keys);
            foreach (var unitId in unitIds)
                TickMovement(unitId, UnityEngine.Time.deltaTime);
        }

        public void MoveTo(EntityId unitId, long moveId, Vector2 destination, Action<EntityId, long> onReached, Action<EntityId, long> onFailed)
        {
            Transform targetTransform;

            if (!_transforms.TryGetValue(unitId, out targetTransform))
            {
                onFailed(unitId, moveId);
                return;
            }

            _active[unitId] = new ActiveMovement(
                moveId,
                targetTransform,
                destination,
                onReached,
                onFailed);
        }

        public void Stop(EntityId unitId, long moveId)
        {
            ActiveMovement movement;

            if (!_active.TryGetValue(unitId, out movement))
                return;

            if (movement.MoveId != moveId)
                return;
            
            _active.Remove(unitId);
        }

        private void TickMovement(EntityId unitId, float deltaTime)
        {
            ActiveMovement movement;
            if (!_active.TryGetValue(unitId, out movement))
                return;

            var currentPos = new Vector2(
                movement.Transform.position.x,
                movement.Transform.position.y);
            
            var nextPos = Vector2.MoveTowards(
                currentPos,
                movement.Destination,
                _moveSpeed * deltaTime);
            
            movement.Transform.position = new Vector3(
                nextPos.x,
                nextPos.y,
                movement.Transform.position.z);

            if (Vector2.Distance(nextPos, movement.Destination) > _reachedDistance)
            {
                return;
            }

            // 도착
            _active.Remove(unitId);
            movement.OnReached(unitId, movement.MoveId);
        }

        private sealed class ActiveMovement
        {
            public ActiveMovement(
                long moveId,
                Transform transform,
                Vector2 destination,
                Action<EntityId, long> onReached,
                Action<EntityId, long> onFailed)
            {
                MoveId = moveId;
                Transform = transform;
                Destination = destination;
                OnReached = onReached;
                OnFailed = onFailed;
            }
            
            public long MoveId { get; }
            public Transform Transform { get; }
            public Vector2 Destination { get; }
            public Action<EntityId, long> OnReached { get; }
            public Action<EntityId, long> OnFailed { get; }
        }
    }
}