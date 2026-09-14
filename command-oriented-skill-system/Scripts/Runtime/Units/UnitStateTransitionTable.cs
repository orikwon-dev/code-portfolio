using System.Collections.Generic;

namespace SkillSystem.Runtime.Units
{
    // 상태 전이 규칙은 한 곳에 모은다
    public sealed class UnitStateTransitionTable
    {
        private static readonly IReadOnlyDictionary<
            UnitActionState,
            HashSet<UnitActionState>> Allowed =
            new Dictionary<UnitActionState, HashSet<UnitActionState>>
            {
                // 각 상태가 어떤 상태로 전이할 수 있는지 지정해둔다
                [UnitActionState.Idle] = new HashSet<UnitActionState>
                {
                    UnitActionState.Moving,
                    UnitActionState.MovingToCast,
                    UnitActionState.Casting,
                    UnitActionState.Attacking,
                    UnitActionState.CrowdControlled,
                    UnitActionState.Dead
                },
                [UnitActionState.Moving] = new HashSet<UnitActionState>
                {
                    UnitActionState.Idle,
                    UnitActionState.MovingToCast,
                    UnitActionState.Casting,
                    UnitActionState.Attacking,
                    UnitActionState.CrowdControlled,
                    UnitActionState.Dead
                },
                [UnitActionState.MovingToCast] = new HashSet<UnitActionState>
                {
                    UnitActionState.Idle,
                    UnitActionState.Casting,
                    UnitActionState.Attacking,
                    UnitActionState.CrowdControlled,
                    UnitActionState.Dead
                },
                [UnitActionState.Casting] = new HashSet<UnitActionState>
                {
                    UnitActionState.Idle,
                    UnitActionState.Attacking,
                    UnitActionState.CrowdControlled,
                    UnitActionState.Dead
                },
                [UnitActionState.Attacking] = new HashSet<UnitActionState>
                {
                    UnitActionState.Idle,
                    UnitActionState.CrowdControlled,
                    UnitActionState.Dead
                },
                [UnitActionState.CrowdControlled] = new HashSet<UnitActionState>
                {
                    UnitActionState.Idle,
                    UnitActionState.Dead
                },
                [UnitActionState.Dead] = new HashSet<UnitActionState>()
            };
        
        public bool CanTransition(UnitActionState from, UnitActionState to)
        {
            HashSet<UnitActionState> states;
            return Allowed.TryGetValue(from, out states)
                    && states.Contains(to);
        }
    }
}