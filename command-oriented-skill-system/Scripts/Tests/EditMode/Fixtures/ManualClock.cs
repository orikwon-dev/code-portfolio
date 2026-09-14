using SkillSystem.Runtime.Time;

// 직접 시간의 흐름을 초단위로 제어할 수 있도록 하여, 테스트를 용이하게 만드는 시간 클래스
public class ManualClock : IClock
{
    public float Now { get; private set; }

    public void Advance(float seconds)
    {
        Now += seconds;
    }
}