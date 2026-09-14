using System.Collections.Generic;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Commands;
using SkillSystem.Runtime.Skills;

namespace SkillSystem.Runtime.Execution
{
    // 스킬 사용 요청과 다르게, 현재 스킬의 진행 상태를 저장하는 클래스
    public sealed class ActiveSkill
    {
        public ActiveSkill(
            ICombatUnit caster,
            SkillDefinition definition,
            SkillCommand command,
            IReadOnlyList<SkillStepDefinition> steps)
        {
            Caster = caster;
            Definition = definition;
            Command = command;
            Steps = steps;
        }
        
        public ICombatUnit Caster { get; }
        public SkillDefinition Definition { get; }
        public SkillCommand Command { get; }
        public IReadOnlyList<SkillStepDefinition> Steps { get; }
        public int StepIndex { get; set; } // 현재 스킬 발동의 어느 지점에 도달했는지
        public float ElapsedInStep { get; set; } // 현재 스텝에서 경과한 시간
        public bool IsComplete { get; set; }
    }
}