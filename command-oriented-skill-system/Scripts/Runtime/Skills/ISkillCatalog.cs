using SkillSystem.Domain.Definitions;

namespace SkillSystem.Runtime.Skills
{
    // 스킬 ID 로 스킬의 정의를 찾는 기능을 위한 인터페이스
    public interface ISkillCatalog
    {
        SkillDefinition Find(string skillId);
    }
}