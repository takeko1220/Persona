using UnityEngine;
using System.Collections.Generic;

public class ActionExecutor : MonoBehaviour
{
    private bool _isWeak = false;
    private bool _isCritical = false;
    private bool _isTechnical = false;
    private int _batonTouchCount = 0;

    /// <summary>
    /// 受け取ったActionDataによって行動をする関数を選択する
    /// </summary>
    /// <param name="actionData">ターゲットや使用者の情報を集めたクラス</param>
    public void SelectExecuteAction(ActionData actionData)
    {
        switch (actionData.actionType)
        {
            case (ActionData.ActionType.Attack):
                ExecuteAttack(actionData);
                break;
            case (ActionData.ActionType.Gun):
                ExecuteGun(actionData);
                break;
            case (ActionData.ActionType.Skill):
                ExecuteSkill(actionData);
                break;
            case (ActionData.ActionType.Item):
                ExecuteItem(actionData);
                break;
            case (ActionData.ActionType.Guard):
                ExecuteGuard(actionData);
                break;
        }
    }
    /// <summary>
    /// 通常攻撃を実行
    /// </summary>
    /// <param name="actionData">計算やターゲットの指定に使うデータ</param>
    private void ExecuteAttack(ActionData actionData)
    {
        if (actionData.Targets.Count > 1)
        {
            Debug.Log("ターゲット過多");
        }

        
    }
    /// <summary>
    /// 銃撃を実行
    /// </summary>
    /// <param name="actionData">計算やターゲットの指定に使うデータ</param>
    private void ExecuteGun(ActionData actionData)
    {

    }
    /// <summary>
    /// スキルを使用
    /// </summary>
    /// <param name="actionData">計算やターゲットの指定に使うデータ</param>
    private void ExecuteSkill(ActionData actionData)
    {

    }
    /// <summary>
    /// アイテムを使用
    /// </summary>
    /// <param name="actionData">計算やターゲットの指定に使うデータ</param>
    private void ExecuteItem(ActionData actionData)
    {

    }
    /// <summary>
    /// ガードを実行
    /// </summary>
    /// <param name="actionData">計算やターゲットの指定に使うデータ</param>
    private void ExecuteGuard(ActionData actionData)
    {

    }
    /// <summary>
    /// ダメージ計算
    /// </summary>
    /// <returns>攻撃のダメージ</returns>
    private int CulculateDamage()
    {
        int result = 0;


        return result;
    }


}
