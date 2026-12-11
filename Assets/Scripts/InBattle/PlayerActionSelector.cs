using UnityEngine;
using Cysharp.Threading.Tasks;

public class PlayerActionSelector : MonoBehaviour
{
    [SerializeField] private TargetSelectManager _targetSelectManager;

    public void MoveCursor(int direction)
    {
        _targetSelectManager.SwitchTarget(direction);
    }

    public void PrepareAttack(Unit actorInfo)
    {
        
    }


}
