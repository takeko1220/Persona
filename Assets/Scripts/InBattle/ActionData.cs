using UnityEngine;
using System.Collections.Generic;

public class ActionData
{
    public enum ActionType
    {
        Attack,
        Gun,
        Guard,
        Skill,
        Item,
    }

    public ActionType actionType { get; private set; }
    public int BatonTouchCount { get; private set; }
    public Unit Actor { get; private set; }
    public List<Unit> Targets { get; private set; }


    //ÉXÉLÉãÇÃIDÇ≈Ç‡Ç¢Ç¢Ç©Ç‡ÅH
    public SkillData SkillData { get; private set; }

    //public ItemData ItemData{ get; private set; }
}
