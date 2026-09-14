using SkillSystem.Runtime.Combat;
using SkillSystem.Runtime.Units;
using UnityEngine;
using UnityEngine.UI;

namespace SkillSystem.Runtime.UI
{
    public class HPIndicator : MonoBehaviour
    {
        // 테스트를 위해 일단 이렇게 작성함
        [SerializeField] private UnitActor _actor;
        [SerializeField] private Slider _gauge;
        private HealthComponent _healthComponent;
        
        private void Awake()
        {
            Debug.Assert(_actor);
            Debug.Assert(_gauge);
        }

        private void Start()
        {
            _healthComponent = _actor.CombatUnit.Health;
            SetMaxValue(_healthComponent.Maximum);
            SetValue(_healthComponent.Current);
        }

        private void Update()
        {
            SetValue(_healthComponent.Current);
        }

        public void SetMaxValue(float maxValue)
        {
            if (_gauge)
            {
                _gauge.maxValue = maxValue;                
            }
        }

        public void SetValue(float value)
        {
            if (_gauge)
            {
                _gauge.value = value;                
            }
        }
    }
}