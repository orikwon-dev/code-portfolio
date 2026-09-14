namespace SkillSystem.Domain.Definitions
{
    public enum SkillUseType{Default, Active}
    public enum TargetMode{None, Unit, Point}
    public enum CombatTeam{Player, Enemy}
    public enum TargetRelation{Enemy, Ally, Self}
    public enum SkillStepKind{Cast, Delay, Instant, Projectile, Area}
    public enum EffectKind{Damage, Heal, AddBuff}
}