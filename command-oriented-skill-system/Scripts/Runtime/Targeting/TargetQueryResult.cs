namespace SkillSystem.Runtime.Targeting
{
    // 타게팅 결과를 한 번에 반환하기 위한 클래스
    public sealed class TargetQueryResult
    {
        public TargetQueryResult(
            TargetData target,
            bool isInRange,
            string failureReason)
        {
            Target = target;
            IsInRange = isInRange;
            FailureReason = failureReason;
        }

        public TargetData Target { get; } // 유효한 타겟을 찾았나?
        public bool IsInRange { get; } // 사거리 안에 있나?
        public string FailureReason { get; } // 타겟 데이터를 생성할 수 없었다면 이유는?
    }
}