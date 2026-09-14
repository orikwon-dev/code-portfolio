using System.Collections.Generic;
using SkillSystem.Domain.Definitions;

namespace SkillSystem.Runtime.Skills
{
    public sealed class SelectedSkillVariant
    {
        /*
           스킬에 바리에이션이 들어간다면 이런 느낌으로 동작할 것이다.
           Index = -1 : definition.Steps
           Index = 0  : definition.Variants[0].Steps
           Index = 1  : definition.Variants[1].Steps
        */
        
        public SelectedSkillVariant(
            int index,
            IReadOnlyList<SkillStepDefinition> steps)
        {
            Index = index;
            Steps = steps;
        }
            
        public int Index { get; }
        public IReadOnlyList<SkillStepDefinition> Steps { get; }
    }
}