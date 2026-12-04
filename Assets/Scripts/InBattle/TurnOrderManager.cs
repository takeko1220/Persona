using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurnOrderManager : MonoBehaviour
{
    [SerializeField] private BattleManager _battleManager;
    [SerializeField] private TurnManager _turnManager;

    private Queue<Unit> actionOrder = new Queue<Unit>();

    /// <summary>
    /// speed参照で行動順を整理する　将来的にターンごとに呼び出しが必要
    /// </summary>
    public void InitializeTurnOrder()
    {
        List<Unit> sortedUnits = _battleManager.FightingUnits.OrderByDescending(a => a.speed).ToList();
        Debug.Log(sortedUnits.Count);
        actionOrder.Clear();

        //speedでソートしたものを行動順として登録する
        foreach (Unit unit in sortedUnits)
        {
            if (unit.currentHp > 0)
            {
                actionOrder.Enqueue(unit);
            }
        }
    }

    /// <summary>
    /// 次の行動UnitをDequeueで"取得"する　参照ではなく中身を取り出すことに注意
    /// </summary>
    /// <returns>次の行動Unit</returns>
    public Unit GetNextOrderUnit()
    {
        if (actionOrder.Count <= 0)
        {
            Debug.LogError("actionOrderが空");
            return null;
        }

        return actionOrder.Dequeue();
    }

    /// <summary>
    /// 次の行動UnitをPeekで"確認"する　参照のみで中身を取り出さない
    /// </summary>
    /// <returns>次の行動Unitの情報</returns>
    public Unit CheckNextOrderUnit()
    {
        if (actionOrder.Count <= 0)
        {
            Debug.LogError("actionOrderが空");
            return null;
        }

        return actionOrder.Peek();
    }

    /// <summary>
    /// 次行動するUnitがいるかどうかの判定　1ターンごとに確認するのに使うかも？
    /// </summary>
    /// <returns>行動するUnitが残っているかどうかのbool</returns>
    public bool HasNextUnit()
    {
        return actionOrder.Count > 0;
    }
}
