using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Targeting;

namespace SkillSystem.Runtime.Skills
{
    public enum SkillRequestSource{Player, Auto}
    
    public sealed class SkillRequest
    {
        public SkillRequest(
            EntityId casterId,
            string skillId,
            TargetRequest targetRequest,
            SkillRequestSource source)
        {
            CasterId = casterId;
            SkillId = skillId;
            TargetRequest = targetRequest;
            Source = source;
        }
        
        public EntityId CasterId { get; }
        public string SkillId { get; }
        public TargetRequest TargetRequest { get; }
        public SkillRequestSource Source { get; }
    }
}