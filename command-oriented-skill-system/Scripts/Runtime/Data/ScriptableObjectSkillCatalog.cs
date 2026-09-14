using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SkillSystem.Domain.Definitions;
using SkillSystem.Runtime.Skills;

namespace SkillSystem.Runtime.Data
{
    public sealed class ScriptableObjectSkillCatalog : ISkillCatalog
    {
        private readonly SkillCatalog _inner;

        public ScriptableObjectSkillCatalog(
            IEnumerable<SkillDefinitionAsset> assets)
        {
            _inner = new SkillCatalog(assets.Select(asset => asset.ToDomain()));
        }
        
        public SkillDefinition Find(string skillId)
        {
            return _inner.Find(skillId);
        }
    }
}