using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

public class TargetSelectManager : MonoBehaviour
{
    [SerializeField] private CursorController _cursorCont;
    private List<Unit> _enemyUnits = new List<Unit>();
    private List<Unit> _playerUnits = new List<Unit>();

    public List<Unit> CurrentTargets { get; private set; } = new List<Unit>();

    private int _currentIndex = 0;

    private void Awake()
    {
        _currentIndex = (int)_enemyUnits.Count / 2;
    }
    /// <summary>
    /// 初期化処理を行う
    /// </summary>
    /// <param name="units">戦場にいるすべてのUnitのコレクション</param>
    public void Initlaize(List<Unit> units)
    {
        CurrentTargets.Clear();
        foreach (var unit in units)
        {
            if (unit.Side == Unit.UnitSide.Player)
            {
                _playerUnits.Add(unit);
            }
            else
            {
                _enemyUnits.Add(unit);
            }

            CurrentTargets = _enemyUnits;
        }

        _cursorCont.MoveTo(CurrentTargets[_currentIndex].transform);
    }
    /// <summary>
    /// 選択中のターゲットを更新する
    /// </summary>
    /// <param name="targets">選択するターゲット</param>
    public void UpdateCurrentTargets(Unit[] targets)
    {
        foreach (Unit target in targets)
        {
            CurrentTargets.Add(target);
        }
    }

    /// <summary>
    /// カーソルを左右に動かす
    /// </summary>
    /// <param name="direction">押されたキーの方向(左右)</param>
    public void SwitchTarget(int direction)
    {
        if (direction < 0 && _currentIndex != 0)
        {
            _currentIndex += direction;
            _cursorCont.MoveTo(CurrentTargets[_currentIndex].transform);
        }
        else
        {
            Debug.Log("左限界");
        }

        if (direction > 0 && _currentIndex < CurrentTargets.Count - 1)
        {
            _currentIndex += direction;
            _cursorCont.MoveTo(CurrentTargets[_currentIndex].transform);
        }
        else
        {
            Debug.Log("右限界");
        }

    }

    /// <summary>
    /// 選択中のUnitのTransformを取得
    /// </summary>
    /// <returns>選択中のUnitのTransform</returns>
    public Transform GetCurrentTargetTransform()
    {
        return CurrentTargets[_currentIndex].transform;
    }
}
