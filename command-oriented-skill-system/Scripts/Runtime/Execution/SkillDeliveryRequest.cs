using System;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Targeting;
using SkillSystem.Runtime.Units;

namespace SkillSystem.Runtime.Execution
{
    public sealed class SkillDeliveryRequest
    {
        public SkillDeliveryRequest(
            long sourceSequence,
            int stepIndex,
            UnitSnapshot caster,
            TargetData target,
            SkillStepDefinition step,
            Action<SkillDeliveryHit> onHit)
        {
            SourceSequence = sourceSequence;
            StepIndex = stepIndex;
            Caster = caster;
            Target = target;
            Step = step;
            OnHitAction = onHit;
        }
        
        public long SourceSequence { get; }
        public int StepIndex { get; }
        public UnitSnapshot Caster { get; }
        public TargetData Target { get; }
        public SkillStepDefinition Step { get; }
        public Action<SkillDeliveryHit> OnHitAction { get; }
    }

    public sealed class SkillDeliveryHit
    {
        public SkillDeliveryHit(
            TargetData target)
        {
            Target = target;
        }
        
        public TargetData Target { get; }
        
    }
}