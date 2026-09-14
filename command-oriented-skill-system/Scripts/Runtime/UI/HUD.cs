using UnityEngine;
using SkillSystem.Runtime.Presentation;

namespace SkillSystem.Runtime.UI
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private SkillInputPresenter _skillInput;
        [SerializeField] private long _targetId;
        
        public void Test()
        {
            _skillInput.RequestFireball(_targetId);
        }
    }
}
