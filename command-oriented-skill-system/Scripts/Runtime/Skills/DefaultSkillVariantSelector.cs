using System.Linq;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Units;

namespace SkillSystem.Runtime.Skills
{
    public sealed class DefaultSkillVariantSelector : ISkillVariantSelector
    {
        public SelectedSkillVariant Select(
            SkillDefinition skillDefinition, 
            UnitSnapshot caster)
        {
            var healthRatio = caster.MaxHealth > 0f 
                ? caster.Health / caster.MaxHealth : 0f;

            var selected = skillDefinition.Variants
                .Select((variant, index) => new VariantCandidate(variant, index))
                .Where(candidate => candidate.Variant.Condition.Matches(
                    new SkillVariantContext(healthRatio)))
                .OrderByDescending(candidate => candidate.Variant.Priority)
                .FirstOrDefault();

            // 체력 비율을 조건으로 하여금 선택되는 스킬 바리에이션이 없다면,
            // 기본 스킬 정보를 반환한다. (인덱스 -1, 기존에 정의된 스킬 데피니션의 스텝)
            if (selected == null)
            {
                return new SelectedSkillVariant(-1, skillDefinition.Steps);                
            }
            
            return new SelectedSkillVariant(
                selected.Index, 
                skillDefinition.Steps);
        }

        private sealed class VariantCandidate
        {
            public VariantCandidate(
                SkillVariantDefinition variant,
                int index)
            {
                Variant = variant;
                Index = index;
            }
            public SkillVariantDefinition Variant { get; }
            public int Index { get; }
        }
    }
}