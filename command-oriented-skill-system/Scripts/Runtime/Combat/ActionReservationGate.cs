namespace SkillSystem.Runtime.Combat
{
    // 서로 다른 스킬이 같은 프레임에 요청되는 것도 방지해야한다.
    // SkillRuntime 의 pending token 은 같은 (런타임)스킬에 대한 중복만 막기 때문에 유닛(캐릭터)의 행동의 중복을 막을 필요도 있다.
    // 커맨드가 실행을 시작하면 이 게이트는 해제된다. 그 직후에는 유닛의 상태가 캐스팅 또는 공격 상태로 바뀌므로 다른 스킬에 대한 커맨드가 실행되는 것이 방지된다.
    public class ActionReservationGate
    {
        public long? PendingToken { get; private set; }

        public bool TryReserve(long token)
        {
            if (PendingToken is not null)
            {
                return false;
            }

            PendingToken = token;
            return true;
        }

        public bool IsReservedBy(long token) => PendingToken == token;

        public void Release(long token)
        {
            if (PendingToken == token)
            {
                PendingToken = null;
            }
        }
    }
}