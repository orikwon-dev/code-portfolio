using SkillSystem.Domain.Common;
using SkillSystem.Runtime.Movement;
using SkillSystem.Runtime.Skills;
using SkillSystem.Runtime.Units;

public sealed class TestMoveToCastController : IMoveToCastController
{
    private long _nextMoveId;
    
    public MoveToCastRequest LastRequest { get; private set; }
    
    public long Begin(ICombatUnit caster, MoveToCastRequest request)
    {
        if (caster.StateMachine.Current != UnitActionState.MovingToCast &&
            !caster.StateMachine.TryTransition(UnitActionState.MovingToCast))
        {
            return 0;
        }
        
        LastRequest = request;
        return ++_nextMoveId;
    }

    public void Cancel(EntityId casterId)
    {
        LastRequest = null;
    }
}