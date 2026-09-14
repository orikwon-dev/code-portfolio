using SkillSystem.Domain.Common;
using SkillSystem.Domain.Definitions;

namespace SkillSystem.Runtime.Execution
{
    public interface ISkillDelivery
    {
        void Start(SkillDeliveryRequest request);
        void Tick(float deltaTime);
        void CancelByCaster(EntityId casterId);
        bool IsComplete { get; }
    }
}