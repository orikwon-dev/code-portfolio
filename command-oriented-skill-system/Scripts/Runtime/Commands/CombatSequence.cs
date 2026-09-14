namespace SkillSystem.Runtime.Commands
{
    // 번호를 생성하는 역할을 수행한다.
    // 여기서 생성한 시퀀스를 커맨드 ID 와 Reservation Token 으로 함께 사용한다.
    public sealed class CombatSequence
    {
        private long _value;

        public long Next()
        {
            return ++_value;
        }
    }
}