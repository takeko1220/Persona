using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SkillDatabase
{
    //ReadOnlyDictionaryの作成と検索機能

    private readonly Dictionary<int, SkillData> Skills;


    /// <summary>
    /// 受け取った翻訳済みJsonをDictionaryに変換
    /// </summary>
    /// <param name="unitDataDefinition">翻訳済みJson</param>
    public SkillDatabase(SkillDataDefinition skillDataDefinition)
    {
        //Skills = skillDataDefinition.skills.ToDictionary(skill => skill.skillId);
    }

    /// <summary>
    /// Dictionary内に引数のキーで登録されたSkillDataを返す
    /// </summary>
    /// <param name="id">欲しいSkillDataのunitId</param>
    /// <returns>Dictionaryのキー"id"に登録されたSkillData</returns>
    public SkillData GetSkillData(int id)
    {
        if (Skills.TryGetValue(id, out SkillData data))
        {
            return data;
        }

        throw new KeyNotFoundException($"skillId: {id} のデータが見つかりません。");
    }
}
