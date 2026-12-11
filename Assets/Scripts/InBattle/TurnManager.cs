using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using System.Threading;

public class TurnManager : MonoBehaviour
{
    [SerializeField] private BattleManager _battleManager;
    [SerializeField] private TurnOrderManager _turnOrderManager;

    private UniTaskCompletionSource<ActionData> _inputSource;


    public enum BattleState
    {
        Initialize,
        PlayerSideTurn,
        EnemySideTurn,
        HoldUp,
    }
    public enum PlayerCommandState
    {
        None,
        TargetSelecting,
        //Attack?
        GunTargeting,
        SkillSelecting,
        ItemSelecting,
    }

    public BattleState CurrentBattleState { get; private set; } = BattleState.Initialize;
    public PlayerCommandState PlayerCmdState { get; private set; } = PlayerCommandState.None;
    public Unit CurrentUnit { get; private set; }

    /// <summary>
    /// 初期化処理
    /// </summary>
    public void Initialize()
    {
        _turnOrderManager.InitializeTurnOrder();

        //ここでDequeueしていることに注意
        CurrentUnit = _turnOrderManager.GetNextOrderUnit();

        UpdateCurrentUnit(CurrentUnit);
        CheckPlayerSideOrEnemySide(CurrentUnit);
    }

    /// <summary>
    /// CurrentBattleStateを更新する
    /// </summary>
    /// <param name="State">変更先のCurrentBattleState</param>
    public void UpdateCurrentBattleState(BattleState State)
    {
        CurrentBattleState = State;
        Debug.Log("CurrentState:" + State);
    }

    /// <summary>
    /// 現在行動中のUnitを更新する
    /// </summary>
    /// <param name="Unit">次に行動するUnit</param>
    public void UpdateCurrentUnit(Unit Unit)
    {
        CurrentUnit = Unit;
        Debug.Log("CurrentUnit:" + Unit);
    }

    /// <summary>
    /// 引数のUnitがPlayer側かEnemy側か判断し、BattleStateを更新
    /// </summary>
    /// <param name="currentUnit">次の行動者</param>
    private void CheckPlayerSideOrEnemySide(Unit currentUnit)
    {
        if (currentUnit.Side == Unit.UnitSide.Player)
        {
            UpdateCurrentBattleState(TurnManager.BattleState.PlayerSideTurn);


            Debug.Log("Side:Player");
        }
        else if (currentUnit.Side == Unit.UnitSide.Enemy)
        {
            UpdateCurrentBattleState(TurnManager.BattleState.EnemySideTurn);
            Debug.Log("Side:Enemy");
        }
        else
        {
            Debug.LogError("不正なtag");
            UpdateCurrentBattleState(TurnManager.BattleState.PlayerSideTurn);
        }
    }

    public async UniTask<ActionData> WaitForPlayerInputAsync(CancellationToken token)
    {
        var source = new UniTaskCompletionSource<ActionData>();
        _inputSource = source;

        try
        {
            return await source.Task.AttachExternalCancellation(token);
        }
        finally
        {
            if (_inputSource == source)
            {
                _inputSource = null;
            }
        }
    }

    /// <summary>
    /// 決定した行動を渡す
    /// </summary>
    /// <param name="actionData">行動に必要なデータ</param>
    public void SubmitAction(ActionData actionData)
    {
        if (_inputSource == null) return;

        var source = _inputSource;
        _inputSource = null;

        source.TrySetResult(actionData);
    }
}
