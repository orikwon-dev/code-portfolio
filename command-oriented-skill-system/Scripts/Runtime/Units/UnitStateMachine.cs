namespace SkillSystem.Runtime.Units
{
    public class UnitStateMachine
    {
        private readonly UnitStateTransitionTable _transitions;

        public UnitStateMachine(
            UnitActionState initial,
            UnitStateTransitionTable transitions)
        {
            Current = initial;
            _transitions = transitions;
        }
        
        public UnitActionState Current { get; private set; }

        public bool TryTransition(UnitActionState next)
        {
            if (!_transitions.CanTransition(Current, next))
            {
                return false;
            }
            
            Current = next;
            return true;
        }

        // 스킬을 사용 가능한 상태인지 체크
        public bool CanAcceptSkillCommand()
        {
            return Current == UnitActionState.Idle ||
                   Current == UnitActionState.Moving ||
                   // 목적지에 도달하기 전에 다른 스킬로 바꿀 수 있으니까
                   Current == UnitActionState.MovingToCast;
        }

        public bool CanTransition(UnitActionState next)
        {
            return _transitions.CanTransition(Current, next);
        }
    }
}