namespace SkillSystem.Runtime.Skills
{
    // 스킬 데이터와 별개로 런타임에서 발동되는 스킬에 대한 정보
    public sealed partial class SkillRuntime
    {
        public SkillRuntime(string skillId)
        {
            SkillId = skillId;
        }

        public string SkillId { get; }
        public float CooldownEndsAt { get; private set; }
        public int SelectedVariantIndex { get; private set; } = -1;
        public long? PendingReservationToken { get; private set; }
        public bool IsReady(float now) => PendingReservationToken is null || now >= CooldownEndsAt;

        internal void SetCooldownEndsAtNow(float value) => CooldownEndsAt = value;
        internal void SetPendingReservationToken(long? token) => PendingReservationToken = token;
        internal void SelectVariant(int index) => SelectedVariantIndex = index;
    }

    // 스킬 예약과 관련된 부분
    public sealed partial class SkillRuntime
    {
        public bool TryReserve(long token, float now)
        {
            if (PendingReservationToken is not null)
            {
                return false;
            }

            if (now < CooldownEndsAt)
            {
                return false;
            }

            SetPendingReservationToken(token);
            return true;
        }

        public bool CommitReservation(
            long token,
            float now,
            float cooldownSeconds)
        {
            if (PendingReservationToken != token)
            {
                return false;
            }

            SetPendingReservationToken(null);
            SetCooldownEndsAtNow(now + cooldownSeconds);
            return true;
        }

        public void ReleaseReservation(long token)
        {
            if (PendingReservationToken == token)
            {
                SetPendingReservationToken(null);
            }
        }
        
        public bool IsReservedBy(long token) => PendingReservationToken == token;
    }
}