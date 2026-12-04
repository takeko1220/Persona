using System;
using System.Collections.Generic;

[Serializable]
public class SkillDataDefinition
{
    public List<SkillData> skills;
}

//Jsonではintで入力、翻訳時に定義したenumに変換する
[Serializable]
public class SkillData
{
    public int skillId;
    public string skillName;
    public int targetType;
    // スキルがなにをするのかの表示(例:小回復　小ダメージ等)
    public int effectLabel;
    
    


    public int attribute;
    public int initialDamage;
    // 1回のスキルで何回ダメージを与えるか(例:大ダメージを3回)
    public int hitCount;
    // 追加効果をまとめたコレクション
    public List<additionalEffectDefinition> additionalEffects;
}

[Serializable]
public class additionalEffectDefinition
{
    /// <summary>
    /// 具体的な追加効果の種類(例:確率で忘却付与、Sp回復)
    /// </summary>
    public int effectType;

}
