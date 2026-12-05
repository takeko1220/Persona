using UnityEngine;

public class TurnManager : MonoBehaviour
{
    [SerializeField] private BattleManager _battleManager;
    [SerializeField] private TurnOrderManager _turnOrderManager;

    public Unit CurrentUnit { get; private set; }

    public BattleState CurrentBattleState{ get; private set; } = BattleState.Initialize;
    public enum BattleState
    {
        Initialize,
        PlayerSideTurn,
        EnemySideTurn,
        HoldUp,
    }

    public void Initialize()
    {
        _turnOrderManager.InitializeTurnOrder();

        //ここでDequeueしていることに注意
        Unit nextOrderUnit = _turnOrderManager.GetNextOrderUnit();

        UpdateCurrentUnit(nextOrderUnit);
        CheckPlayerSideOrEnemySide(nextOrderUnit);
    }

    public void UpdateBattleState(BattleState State)
    {
        CurrentBattleState = State;
        Debug.Log("CurrentState:" + State);
    }

    public void UpdateCurrentUnit(Unit Unit)
    {
        CurrentUnit = Unit;
        Debug.Log("CurrentUnit:" + Unit);
    }

    /// <summary>
    /// 引数のUnitがPlayer側かEnemy側か判断し、BattleStateを更新
    /// </summary>
    /// <param name="unit">次の行動者</param>
    private void CheckPlayerSideOrEnemySide(Unit unit)
    {
        if (unit.Side == Unit.UnitSide.Player)
        {
            UpdateBattleState(TurnManager.BattleState.PlayerSideTurn);
            Debug.Log("Side:Player");
        }
        else if (unit.Side == Unit.UnitSide.Enemy)
        {
            UpdateBattleState(TurnManager.BattleState.EnemySideTurn);
            Debug.Log("Side:Enemy");
        }
        else
        {
            Debug.LogError("不正なtag");
            UpdateBattleState(TurnManager.BattleState.PlayerSideTurn);
        }
    }


}
