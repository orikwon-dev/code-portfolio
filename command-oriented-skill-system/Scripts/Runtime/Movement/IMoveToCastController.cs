using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Skills;

namespace SkillSystem.Runtime.Movement
{
    public interface IMoveToCastController
    {
        long Begin(ICombatUnit caster, MoveToCastRequest request);
        void Cancel(EntityId casterId);
    }
}