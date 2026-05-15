

using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
public class InputBuffer : MonoBehaviour
{
    public event Action<Vector2> MoveInput;
    [SerializeField] private float _bufferTime = 0.5f; // バッファ時間
    private PlayerInput _playerInput;
    private InputAction _moveAction;
    private InputAction _jumpAction;

    private void Awake()
    {
        _playerInput = Locator.Instance.Resolve<PlayerInput>();
        _moveAction = _playerInput.actions["Move"];
        _jumpAction = _playerInput.actions["Jump"];
    }

    private void OnEnable()
    {
        _jumpAction.performed += OnJump;
    }

    private void OnDisable()
    {
        _jumpAction.performed -= OnJump;
    }
    private void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 input = ctx.ReadValue<Vector2>();
        MoveInput?.Invoke(input);
    }

    private void OnJump(InputAction.CallbackContext ctx)
    {
        Debug.Log("Jump");
    }

}