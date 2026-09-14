using System;
using System.Collections.Generic;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Commands;
using SkillSystem.Runtime.Targeting;
using SkillSystem.Runtime.Units;

namespace SkillSystem.Runtime.Execution
{
    public sealed class SkillEffectResolver
    {
        private readonly CombatSequence _sequence;
        
        public SkillEffectResolver(CombatSequence sequence)
        {
            _sequence = sequence;
        }

        public IReadOnlyList<CombatCommand> Resolve(
            SkillCommand source,
            UnitSnapshot caster,
            TargetData target,
            IReadOnlyList<EffectDefinition> effects)
        {
            var command = new List<CombatCommand>();

            foreach (var effect in effects)
            {
                if(!target.UnitId.HasValue) continue;
                
                var targetId = target.UnitId.Value;
                switch (effect.Kind)
                {
                    case EffectKind.Damage:
                        command.Add(
                            new ChangeHealthCommand(
                                _sequence.Next(),
                                caster.Id,
                                targetId,
                                -effect.Amount,
                                source.SkillId));
                        break;
                    
                    case EffectKind.Heal:
                        command.Add(
                            new ChangeHealthCommand(
                                _sequence.Next(),
                                caster.Id,
                                targetId,
                                effect.Amount,
                                source.SkillId));
                        break;
                    
                    case EffectKind.AddBuff:
                        if (string.IsNullOrWhiteSpace(effect.BuffId))
                        {
                            throw new InvalidOperationException(
                                "AddBuff requires BuffId.");
                        }
                        
                        command.Add(
                            new ApplyBuffCommand(
                                _sequence.Next(),
                                caster.Id,
                                targetId,
                                effect.BuffId,
                                effect.DurationSeconds));
                        break;
                }
            }
            
            return command;
        }
    }
}