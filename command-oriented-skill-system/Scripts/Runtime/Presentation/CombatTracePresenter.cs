using UnityEngine;
using SkillSystem.Runtime.Skills;

namespace SkillSystem.Runtime.Presentation
{
    public static class CombatTracePresenter
    {
        public static void WriteRequest(string skillId, SkillRequestResult result)
        {
            Debug.Log(
                $"[SkillRequest] " +
                $"skill={skillId} "+
                $"outcome={result.Outcome} " +
                $"reason={result.RejectReason} " +
                $"sequence={result.CommandSequence}");
        }
    }
}