using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Targeting;

namespace SkillSystem.Runtime.Movement
{
    // 스킬 요청을 넣었는데, 타겟은 유효하지만 Is In Range 판정을 통과하지 못했다면,
    // Skill Command, Reservation 을 생성하지 않고 이 요청을 생성해 사거리내로 이동하게끔 만든다.
    public sealed class MoveToCastRequest
    {
        public MoveToCastRequest(
            SkillRequest originalRequest, // 처음 들어왔던 스킬 요청 (이동이 끝나면 이걸 발동한다 - 취소되지 않는다면)
            TargetData targetAtRequest, // 처음 타겟을 쿼리했을 때의 타겟 정보이다. 목적지 계산용 정보이며, 목적지 도착 시 최종적으로 스킬을 발동할 때의 정보로는 쓰이지 않음.
            float desiredRange          // 얼마나 가까이 가야하는가?
            )
        {
            OriginalRequest = originalRequest;
            TargetAtRequest = targetAtRequest;
            DesiredRange = desiredRange;
        }
        
        public SkillRequest OriginalRequest { get; }
        public TargetData TargetAtRequest { get; }
        public float DesiredRange { get; }
    }
}