namespace SkillSystem.Runtime.Time
{
    // 유니티의 Time.time 을 직접 쓰지 않는 이유
    // 테스트에서 마음대로 시간을 조절하기 어렵기도 해서 다른 기능으로 교체할 수 있게끔 구조를 잡은 것이다.
    public interface IClock
    {
        float Now { get; }
    }
}