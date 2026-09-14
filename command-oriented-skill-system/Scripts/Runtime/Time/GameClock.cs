namespace SkillSystem.Runtime.Time
{
    public class GameClock : IClock
    {
        public float Now
        {
            get { return UnityEngine.Time.time; }
        }
    }
}