namespace SkillSystem.Runtime.Skills
{
    // 스킬 사용 예약 요청 실패 사례
    public enum SkillRejectReason
    {
        None,
        CasterNotFound,
        CasterDead,
        InvalidState,
        UnknownSkill,
        UnknownSkillRuntime,
        CoolDown,
        InsufficientResource,
        AlreadyReserved,
        InvalidTarget,
        OutOfRange,
        MoveToCastUnavailable
    }

    public enum SkillRequestOutcome
    {
        Queued,       // 예약 접수됨
        MovingToCast, // 사거리 내로 이동함(예약된게 아님)
        Rejected,     // 스킬 예약 거부됨
    }
    
    public sealed class SkillRequestResult
    {
        public SkillRequestResult(
            SkillRequestOutcome outcome,
            SkillRejectReason rejectReason,
            long? commandSequence = null)
        {
            Outcome = outcome;
            RejectReason = rejectReason;
            CommandSequence = commandSequence;
        }
        
        public SkillRequestOutcome Outcome { get; }
        public SkillRejectReason RejectReason { get; }
        public long? CommandSequence { get; }
    }
}