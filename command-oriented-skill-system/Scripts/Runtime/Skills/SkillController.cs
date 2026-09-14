using System.Linq;
using SkillSystem.Domain.Common;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Combat;
using SkillSystem.Runtime.Commands;
using SkillSystem.Runtime.Movement;
using SkillSystem.Runtime.Targeting;
using SkillSystem.Runtime.Time;

namespace SkillSystem.Runtime.Skills
{
    public sealed class SkillController
    {
        private readonly ICombatUnitRepository _units; // 엔티티 아이디로 유닛을 조회할 수 있게 해주는 저장소
        private readonly ISkillCatalog _catalog;       // 스킬의 정적 정보를 모아둔 저장소
        private readonly ITargetingQuery _targeting;
        private readonly ISkillVariantSelector _variant;
        private readonly CombatSequence _sequence;
        private readonly CombatCommandQueue _queue;
        private readonly IMoveToCastController _moveToCast;
        private readonly IClock _clock;

        public SkillController(
            ICombatUnitRepository units,
            ISkillCatalog catalog,
            ITargetingQuery targeting,
            ISkillVariantSelector variant,
            CombatSequence sequence,
            CombatCommandQueue queue,
            IMoveToCastController moveToCast,
            IClock clock)
        {
            _units = units;
            _catalog = catalog;
            _targeting = targeting;
            _variant = variant;
            _sequence = sequence;
            _queue = queue;
            _moveToCast = moveToCast;
            _clock = clock;
        }

        // 대망의 스킬 사용 요청하기
        public SkillRequestResult TryRequest(
            SkillRequest request,
            WorldSnapshot world)
        {
            // 스킬 시전자에 대한 체크들
            var caster = _units.Find(request.CasterId);
            if (caster == null)
            {
                return Reject(SkillRejectReason.CasterNotFound);                
            }

            if (!caster.Snapshot.IsAlive)
            {
                return Reject(SkillRejectReason.CasterDead);
            }

            if (!caster.Snapshot.CanUseSkills ||
                !caster.StateMachine.CanAcceptSkillCommand())
            {
                return Reject(SkillRejectReason.InvalidState);
            }
            
            // 스킬 자체에 대한 체크 시작
            var definition = _catalog.Find(request.SkillId);
            if (definition == null)
            {
                return Reject(SkillRejectReason.UnknownSkill);
            }

            var runtime = caster.GetSkillRuntime(definition.Id);
            if (runtime == null)
            {
                return Reject(SkillRejectReason.UnknownSkillRuntime);
            }

            // 이미 다른 행동들로 예약되어 있다면 스킬 추가 예약 불가
            if (caster.ActionGate.PendingToken != null ||
                runtime.PendingReservationToken != null)
            {
                return Reject(SkillRejectReason.AlreadyReserved);
            }

            if (!runtime.IsReady(_clock.Now))
            {
                return Reject(SkillRejectReason.CoolDown);
            }

            if (caster.ResourcePool.Available < definition.ResourceCost)
            {
                return Reject(SkillRejectReason.InsufficientResource);
            }

            var selected = _variant.Select(definition, caster.Snapshot);
            var areaRadius = selected.Steps
                .Where(step => step.Kind == SkillStepKind.Area)
                .Select(step => step.Radius)
                .DefaultIfEmpty(0).Max();

            var targetResult = _targeting.Resolve(
                definition.Targeting,
                areaRadius,
                caster.Snapshot,
                request.TargetRequest,
                world);

            if (targetResult.Target == null)
            {
                return Reject(SkillRejectReason.InvalidTarget);
            }

            // 타겟은 유효하지만, 사거리 밖에 있을 때의 처리
            if (!targetResult.IsInRange)
            {
                var moveRequest = new MoveToCastRequest(
                    request,
                    targetResult.Target,
                    definition.Targeting.MaxRange);

                var moveId = _moveToCast.Begin(caster, moveRequest);
                if (moveId == 0)
                {
                    return Reject(SkillRejectReason.MoveToCastUnavailable);
                }

                return new SkillRequestResult(
                    SkillRequestOutcome.MovingToCast,
                    SkillRejectReason.OutOfRange);
            }

            var sequence = _sequence.Next();
            var reservation = SkillReservation.TryCreate(
                sequence,
                runtime,
                caster.ResourcePool,
                caster.ActionGate,
                definition.ResourceCost,
                _clock.Now,
                definition.CooldownSeconds);

            // 아래 두 사유로 반환하는건, SkillReservation.TryCreate 내부에서 알 수 있다. 
            if (reservation == null)
            {
                if (caster.ActionGate.PendingToken != null ||
                    runtime.PendingReservationToken != null)
                {
                    return Reject(SkillRejectReason.AlreadyReserved);
                }
                
                return Reject(SkillRejectReason.InsufficientResource);
            }
            
            runtime.SelectVariant(selected.Index);
            
            var command = new SkillCommand(
                sequence,
                caster.Id,
                definition.Id,
                selected.Index,
                targetResult.Target,
                reservation);
            
            _queue.Enqueue(command);

            return new SkillRequestResult(
                SkillRequestOutcome.Queued,
                SkillRejectReason.None,
                sequence);
        }

        private static SkillRequestResult Reject(SkillRejectReason reason)
        {
            return new SkillRequestResult(
                SkillRequestOutcome.Rejected, reason);
        }
    }
}