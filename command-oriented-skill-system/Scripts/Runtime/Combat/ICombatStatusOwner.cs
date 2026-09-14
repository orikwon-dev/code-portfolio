namespace SkillSystem.Runtime.Combat
{
    // 모든 전투 유닛이 체력과 버프를 가질 필요는 없을 수도 있다.
    // 그래서 이를 구분하기 위한 체력과 버프를 지닌 별도의 인터페이스를 만들었다.
    public interface ICombatStatusOwner
    {
        HealthComponent Health { get; }
        BuffComponent Buffs { get; }
    }
}