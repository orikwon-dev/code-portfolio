using SkillSystem.Domain.Common;
using SkillSystem.Domain.Definitions;

namespace SkillSystem.Runtime.Execution
{
    public interface ISkillDeliveryFactory
    {
        ISkillDelivery Create(SkillStepKind kind);
        void Tick(float deltaTime);
        void CancelByCaster(EntityId casterId);
    }
}