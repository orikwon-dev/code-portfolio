using System;
using System.Collections.Generic;
using System.Linq;
using SkillSystem.Domain.Common;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Commands;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;
using SkillSystem.Runtime.Units;
using UnityEditor.IMGUI.Controls;

namespace SkillSystem.Runtime.Execution
{
    public sealed class SkillExecutor
    {
        private readonly ISkillCatalog _catalog;
        private readonly ISkillDeliveryFactory _deliveryFactory;
        private readonly SkillEffectResolver _effects;
        private readonly CombatCommandQueue _commands;

        // 한계점(?): 유닛 하나가 하나의 스킬을 발동할 수 있다
        private readonly Dictionary<EntityId, ActiveSkill> _active = new();

        public SkillExecutor(
            ISkillCatalog catalog,
            ISkillDeliveryFactory deliveryFactory,
            SkillEffectResolver effects,
            CombatCommandQueue commands)
        {
            _catalog = catalog;
            _deliveryFactory = deliveryFactory;
            _effects = effects;
            _commands = commands;
        }

        public bool CanStart(
            ICombatUnit caster
            , SkillCommand command)
        {
            if (_active.ContainsKey(caster.Id))
            {
                return false;
            }

            var definition
                = _catalog.Find(command.SkillId);

            if (definition == null)
            {
                return false;
            }

            IReadOnlyList<SkillStepDefinition> steps;
            if (command.VariantIndex == -1)
            {
                steps = definition.Steps;
            }
            else if (command.VariantIndex >= 0 &&
                     command.VariantIndex < definition.Variants.Count)
            {
                steps =
                    definition.Variants[command.VariantIndex].Steps;
            }
            else
            {
                return false;
            }

            if (steps.Count == 0)
            {
                return false;
            }

            var nextState =
                steps[0].Kind == SkillStepKind.Cast
                    ? UnitActionState.Casting
                    : UnitActionState.Attacking;

            return caster.StateMachine.CanTransition(nextState);
        }

        public void Start(
            ICombatUnit caster
            , SkillCommand command)
        {
            if (!CanStart(caster, command))
            {
                throw new InvalidOperationException(
                    $"Cannot start skill for caster: {caster.Id}");
            }

            var definition
                = _catalog.Find(command.SkillId);
            if (definition == null)
            {
                throw new InvalidOperationException(
                    $"Missing skill: {command.SkillId}");
            }

            IReadOnlyList<SkillStepDefinition> steps;
            if (command.VariantIndex == -1)
            {
                steps = definition.Steps;
            }
            else
            {
                steps =
                    definition.Variants[command.VariantIndex].Steps;
            }

            var firstState =
                steps[0].Kind == SkillStepKind.Cast
                    ? UnitActionState.Casting
                    : UnitActionState.Attacking;

            if (!caster.StateMachine.TryTransition(firstState))
            {
                throw new InvalidOperationException(
                    "Skill command entered an invalid unit state.");
            }

            // 실시간으로 스킬 구동 상태를 지님
            var active = new ActiveSkill(caster, definition, command, steps);
            _active.Add(caster.Id, active);
        }

        public void Tick(float deltaTime)
        {
            foreach (var active in _active.Values.ToArray())
            {
                TickActive(active, deltaTime);
            }

            foreach (var completed in _active.Values
                         .Where(value => value.IsComplete)
                         .ToArray())
            {
                completed.Caster.StateMachine
                    .TryTransition(UnitActionState.Idle);

                _active.Remove(completed.Caster.Id);
            }
        }

        public void CancelByCaster(EntityId casterId)
        {
            _active.Remove(casterId);
            _deliveryFactory.CancelByCaster(casterId);
        }

        private void TickActive(ActiveSkill active, float deltaTime)
        {
            if (active.StepIndex >= active.Steps.Count)
            {
                active.IsComplete = true;
                return;
            }

            var step = active.Steps[active.StepIndex];
            active.ElapsedInStep += deltaTime;

            if (step.Kind == SkillStepKind.Cast ||
                step.Kind == SkillStepKind.Delay)
            {
                TickTimedStep(active, step);
                return;
            }

            if (step.Kind == SkillStepKind.Instant)
            {
                EnqueueEffects(
                    active,
                    step.Effects,
                    active.Command.TargetData);

                Advance(active);
                return;
            }

            if (step.Kind == SkillStepKind.Projectile ||
                step.Kind == SkillStepKind.Area)
            {
                StartDelivery(active, step);
                Advance(active);
                return;
            }

            throw new NotSupportedException(
                step.Kind.ToString());
        }

        private void TickTimedStep(
            ActiveSkill active, 
            SkillStepDefinition step)
        {
            if (active.ElapsedInStep < step.DurationSeconds)
            {
                return;
            }

            Advance(active);
            
            if(step.Kind == SkillStepKind.Cast)
            {
                active.Caster.StateMachine
                    .TryTransition(UnitActionState.Attacking);
            }
        }

        private void StartDelivery(
            ActiveSkill active,
            SkillStepDefinition step)
        {
            var delivery =
                _deliveryFactory.Create(step.Kind);

            var request =
                new SkillDeliveryRequest(
                    active.Command.Sequence,
                    active.StepIndex,
                    active.Caster.Snapshot,
                    active.Command.TargetData,
                    step,
                    hit =>
                        EnqueueEffects(
                            active,
                            step.Effects,
                            hit.Target));
            
            delivery.Start(request);
        }

        private void EnqueueEffects(
            ActiveSkill active,
            IReadOnlyList<EffectDefinition> effects,
            TargetData target)
        {
            var commands =
                _effects.Resolve(
                    active.Command,
                    active.Caster.Snapshot,
                    target, effects);

            foreach (var command in commands)
            {
                _commands.Enqueue(command);
            }
        }

        private static void Advance(ActiveSkill active)
        {
            active.StepIndex++;
            active.ElapsedInStep = 0f;
        }
    }
}