using UnityEngine;

public class BattleDatabase
{
    //UnitDatabase‚ÆSkillDatabase‚ð‚Ü‚Æ‚ß‚é
    public UnitDatabase UnitDatabase { get; private set; }
    public SkillDatabase SkillDatabase { get; private set; }

    public BattleDatabase(UnitDatabase unitdatabase,SkillDatabase skillDatabase)
    {
        this.UnitDatabase = unitdatabase;
        this.SkillDatabase = skillDatabase;
    }

}
