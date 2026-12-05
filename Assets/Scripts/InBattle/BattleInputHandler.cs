using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class BattleInputHandler : MonoBehaviour
{
    [SerializeField] private PlayerActionSelector _actionSelector;
    [SerializeField] private ActionExecutor _actionExecutor;
    private PlayerInput _playerInput;


    private void Awake()
    {
        _playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        _playerInput.Battle.Attack.performed += OnAttack;
        _playerInput.Battle.Gun.performed += OnGun;
        _playerInput.Battle.Guard.performed += OnGuard;
        _playerInput.Battle.OpenSkillPanel.performed += OpenSkillPanel;
        _playerInput.Battle.OpenItemPanel.performed += OpenItemPanel;
        _playerInput.Battle.Targeting.performed += OnTargeting;


        _playerInput.Battle.Enable();
    }
    private void OnDisable()
    {
        _playerInput.Battle.Attack.performed -= OnAttack;
        _playerInput.Battle.Gun.performed -= OnGun;
        _playerInput.Battle.Guard.performed -= OnGuard;
        _playerInput.Battle.OpenSkillPanel.performed -= OpenSkillPanel;
        _playerInput.Battle.OpenItemPanel.performed -= OpenItemPanel;

        _playerInput.Battle.Disable();
    }

    private void OnTargeting(InputAction.CallbackContext context)
    {
        if (context.control is not KeyControl keyControl) return;

        switch (keyControl.keyCode)
        {
            case Key.A:
                _actionSelector.MoveCursor(-1);
                break;
            case Key.LeftArrow:
                _actionSelector.MoveCursor(-1);
                break;


            case Key.D:
                _actionSelector.MoveCursor(1);
                break;
            case Key.RightArrow:
                _actionSelector.MoveCursor(1);
                break;

            default:
                Debug.LogError("ïsê≥Ç»ì¸óÕ");
                break;
        }

    }
    private void OnAttack(InputAction.CallbackContext context)
    {
        Debug.Log("OnAttack");
    }
    private void OnGun(InputAction.CallbackContext context)
    {
        Debug.Log("OnGun");
    }
    private void OnGuard(InputAction.CallbackContext context)
    {
        Debug.Log("OnGuard");
    }
    private void OpenSkillPanel(InputAction.CallbackContext context)
    {
        Debug.Log("OpenSkillPanel");
        //_playerInput.BattleUIÇ…êÿÇËë÷Ç¶
    }
    private void OpenItemPanel(InputAction.CallbackContext context)
    {
        Debug.Log("OpenItemPanel");
        //_playerInput.BattleUIÇ…êÿÇËë÷Ç¶
    }
}
