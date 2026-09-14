using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Units;

namespace SkillSystem.Runtime.Skills
{
    public interface ISkillVariantSelector
    {
        SelectedSkillVariant Select(
            SkillDefinition skillDefinition,
            UnitSnapshot caster);
    }
}