using System;
using UnityEngine;
using UnityEngine.InputSystem;
public enum CombatInputs
{
    Primary,
    Secondary
}
public class PlayerInputHandler : MonoBehaviour
{
    private Vector2 rawMovementInput;
    public int NormalInputX { get; private set; }
    public int NormalInputY { get; private set; }
    public bool JumpInput { get; private set; }
    public bool JumpCut { get; private set; }
    public bool InteractiveInput { get; private set; }
    public bool[] AttackInputs { get; private set; }
    [SerializeField]
    private float jumpBufferingTime = 0.2f;

    private float jumpInputTime;

    private void Start()
    {
        int count = Enum.GetValues(typeof(CombatInputs)).Length;
        AttackInputs = new bool[count];
    }

    private void Update()
    {
        CheckJumpInputHoldTime();
    }

    public void OnMovementInput(InputAction.CallbackContext context)
    {
        rawMovementInput = context.ReadValue<Vector2>();
        NormalInputX = Mathf.RoundToInt(rawMovementInput.x);
        NormalInputY = Mathf.RoundToInt(rawMovementInput.y);
    }

    public void OnJumpInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            JumpInput = true;
            JumpCut = false;
            jumpInputTime = Time.time;
        }
        else if (context.canceled)
        {
            JumpCut = true;
        }
    }
    public void PerformJump()
    {
        JumpInput = false;
    }
    public void CheckJumpInputHoldTime()
    {
        if (Time.time >= jumpInputTime + jumpBufferingTime)
        {
            JumpInput = false;
        }
    }
    public void OnInteractiveInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            InteractiveInput = true;
        }
        else if (context.canceled)
        {
            InteractiveInput = false;
        }
    }
    public void PerformInteractive()
    {
        InteractiveInput = false;
    }

    public void OnPrimaryAttackInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            AttackInputs[(int)CombatInputs.Primary] = true;
        }
        else if (context.canceled)
        {
            AttackInputs[(int)CombatInputs.Primary] = false;
        }
    }
    public void PerformPrimaryAttack()
    {
        AttackInputs[(int)CombatInputs.Primary] = false;
    }
    public void OnSecondaryAttackInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            AttackInputs[(int)CombatInputs.Secondary] = true;
        }
        else if (context.canceled)
        {
            AttackInputs[(int)CombatInputs.Secondary] = false;
        }
    }
}