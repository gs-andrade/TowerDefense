[System.Serializable]
public class SkillConfig
{
    public SkillOrStatusTrigger SkillTrigger;
    public SkillType SkillType;
    public SpellAllianceEffect AllianceEffect;
}
public enum SkillType
{
    Strike,
    Taunt,
    GainGold,
    GainMana,
}
