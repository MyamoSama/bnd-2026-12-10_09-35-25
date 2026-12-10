using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PrisonerMovement))]
public class PrisonerInputController : MonoBehaviour
{
    [Header("멀티플레이 내 조작 권한 여부 (1인 테스트 중에는 true)")]
    [SerializeField] private bool canControlLocal = true;

    private PrisonerMovement movement;

    private void Awake()
    {
        movement = GetComponent<PrisonerMovement>();
    }

    private void Update()
    {
        if (movement == null)
        {
            return;
        }

        if (!canControlLocal)
        {
            movement.SetMoveInput(Vector2.zero);
            return;
        }

        Vector2 moveDirection = ReadKeyboardMoveDirection();
        movement.SetMoveInput(moveDirection);
    }

    private Vector2 ReadKeyboardMoveDirection()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return Vector2.zero;
        }

        float x = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            x -= 1f;
        }
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            x += 1f;
        }

        float y = 0f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
        {
            y -= 1f;
        }
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
        {
            y += 1f;
        }

        return new Vector2(x, y);
    }

    public void SetCanControlLocal(bool enabledControl)
    {
        canControlLocal = enabledControl;

        if (!canControlLocal && movement != null)
        {
            movement.SetMoveInput(Vector2.zero);
        }
    }
}