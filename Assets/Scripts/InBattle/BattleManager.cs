using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private TurnManager _turnManager;
    [SerializeField] private TurnOrderManager _turnOrderManager;
    [SerializeField] private ActionExecutor _actionExecutor;
    [SerializeField] private CursorController _cursorController;
    [SerializeField] private TargetSelectManager _targetSelect;
    [SerializeField] private GameObject _unitRoot;

    //Scene開始時のInitalizeAllでUnitコンポーネント入りオブジェクト取得


    //TurnOrderManagerの参照用 兼　初期化用コレクション
    [SerializeField] public List<Unit> FightingUnits;

    public List<Unit> PlayerUnits = new List<Unit>();
    public List<Unit> EnemyUnits = new List<Unit>();
    private void Start()
    {
        InitializeAll();
        Debug.Log("InitializeAll");
    }

    private void InitializeAll()
    {
        //シーン内のUnit入りオブジェクト取得
        //Unit[] Units = GetComponentsInChildren<Unit>();
        //FightingUnits = Units.ToList<Unit>();

        foreach (Unit unit in FightingUnits)
        {
            if (unit.Side == Unit.UnitSide.Player)
            {
                PlayerUnits.Add(unit);
            }
            else if (unit.Side == Unit.UnitSide.Enemy)
            {
                EnemyUnits.Add(unit);
            }
        }
        //仮処理 登録済みUnitにデータベースからデータを持ってきて初期化
        foreach (var value in FightingUnits)
        {
            if (GameManager.Instance == null) return;
            value.Initialize(GameManager.Instance.BattleDatabase.UnitDatabase.GetUnitData(value._initialId));
        }

        //行動順の初期化と最初に行動するUnit、そのenumをみてBattleStateを設定する
        _turnManager.Initialize();
        _targetSelect.Initlaize(FightingUnits);
        _cursorController.Initialize();
    }
}
