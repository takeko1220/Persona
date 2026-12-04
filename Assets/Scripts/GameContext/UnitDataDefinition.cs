using System;
using System.Collections.Generic;

[Serializable]
public class UnitDataDefinition
{
    public List<UnitData> units;
}

[Serializable]
public class UnitData
{
    public int unitId;
    public string unitName;
    public int initialLevel;

    public int maxHp;
    public int maxSp;

    public int power;
    public int magic;
    public int defence;
    public int speed;
    public int luck;
}
