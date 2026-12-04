using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UnitDatabase
{
    //ReadOnlyDictionaryの作成と検索機能

    private readonly Dictionary<int,UnitData> Units;


    /// <summary>
    /// 受け取った翻訳済みJsonをDictionaryに変換
    /// </summary>
    /// <param name="unitDataDefinition">翻訳済みJson</param>
    public UnitDatabase(UnitDataDefinition unitDataDefinition)
    {
        Units = unitDataDefinition.units.ToDictionary(unit => unit.unitId);
    }

    /// <summary>
    /// Dictionary内に引数のキーで登録されたUnitDataを返す
    /// </summary>
    /// <param name="id">欲しいUnitDataのunitId</param>
    /// <returns>Dictionaryのキー"id"に登録されたUnitData</returns>
    public UnitData GetUnitData(int id)
    {
        if(Units.TryGetValue(id,out UnitData data))
        {
            return data;
        }
        else
        {
            Debug.LogError($"Id: {id} のデータが見つかりません。");
            return null;
        }
    }
}
