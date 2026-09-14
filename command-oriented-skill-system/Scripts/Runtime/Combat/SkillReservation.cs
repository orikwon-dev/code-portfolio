using System;
using JetBrains.Annotations;
using SkillSystem.Runtime.Skills;

namespace SkillSystem.Runtime.Combat
{
    // 스킬 하나를 사용하기 위해 필요한 예약(?)을 하나로 묶은 클래스
    public sealed class SkillReservation
    {
        // 스킬 자체, 리소스, 유닛의 행동 세 축의 예약 기능을 묶음
        private readonly SkillRuntime _runtime;
        private readonly ResourcePool _resource;
        private readonly ActionReservationGate _actionGate;
        private readonly float _cooldownSeconds;
        
        private bool _completed;

        private SkillReservation(
            long token,
            SkillRuntime runtime,
            ResourcePool resource,
            ActionReservationGate actionGate,
            float cooldownSeconds)
        {
            Token = token;
            _runtime = runtime;
            _resource = resource;
            _actionGate = actionGate;
            _cooldownSeconds = cooldownSeconds;
        }
        
        public long Token { get; }

        [CanBeNull]
        public static SkillReservation TryCreate(
            long token,
            SkillRuntime runtime, 
            ResourcePool resource,
            ActionReservationGate actionGate,
            int resourceCost,
            float now,
            float cooldownSeconds)
        {
            
            // token : 예약 묶음의 번호로 이해한다. 행동권, 자원, 스킬 세 가지의 예약을 한 번호로 묶어서 처리하기 위함이다.
            
            // 1단계: 유닛의 행동권 수준에서 예약 평가한다. 다른 커맨드가 행동권을 잡지 않았는지 먼저 체크한다.
            if (!actionGate.TryReserve(token))
            {
                return null;
            }

            // 2단계: 리소스(마나) 수준에서 예약 평가
            if (!resource.TryReserve(token, resourceCost))
            {
                actionGate.Release(token);
                return null;
            }
            
            // 3단계: 스킬 자체적인 수준(쿨타임 등)에서 예약 평가
            if (!runtime.TryReserve(token, now))
            {
                resource.Release(token);
                actionGate.Release(token);
                return null;
            }

            return new SkillReservation(
                token, runtime, resource, actionGate, cooldownSeconds);
        }
        
        // 실제 예약 수행
        public bool Commit(float now)
        {
            if (_completed)
            {
                return false;
            }

            if (!_actionGate.IsReservedBy(Token))
            {
                return false;
            }

            if (!_resource.IsReservedBy(Token))
            {
                return false;
            }

            if (!_runtime.IsReservedBy(Token))
            {
                return false;
            }
            
            if(!_resource.Commit(Token))
                throw new InvalidOperationException(
                    "Reserved resource was unavailable.");

            if (!_runtime.CommitReservation(
                    Token,
                    now,
                    _cooldownSeconds))
            {
                throw new InvalidOperationException(
                    "Resource and skill reservation diverged.");
            }
            
            _actionGate.Release(Token);
            _completed = true;
            return true;
        }

        // 실행 전에 커맨드를 버릴 때 호출한다.
        public void Release()
        {
            if (_completed)
            {
                return;
            }
            
            _resource.Release(Token);
            _runtime.ReleaseReservation(Token);
            _actionGate.Release(Token);
            _completed = true;
        }
    }
}