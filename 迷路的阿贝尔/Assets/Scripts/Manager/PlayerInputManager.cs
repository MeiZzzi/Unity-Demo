using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : SingletonMono<PlayerInputManager>
{
    private PlayerInputHandler _playerInputHander;
    private PlayerInput playerInput;
    public PlayerInputHandler PlayerInputHander { get => _playerInputHander; }

    private bool isPlayerInNPCRange;
    private PlayerInputManager() { }

    private void Awake()
    {
        _playerInputHander = FindObjectOfType<PlayerInputHandler>();
        playerInput = FindObjectOfType<PlayerInput>();
    }

    private void Update()
    {
        if (isPlayerInNPCRange)
        {
            if (_playerInputHander.InteractiveInput)
            {
                _playerInputHander.PerformInteractive();
                EventManager.TriggerEventListener(EventName.PlayerInteract);
            }
        }
    }

    public void PlayerEnterNPCRange()
    {
        isPlayerInNPCRange = true;
    }
    public void PlayeLeaveNPCRange()
    {
        isPlayerInNPCRange = false;
    }
    public void DisableInput()
    {
        playerInput.enabled = false;
    }
    public void EnableInput()
    {
        playerInput.enabled = true;
    }
}