using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PrisonerMovement))]
public class PrisonerInputController : MonoBehaviour
{
    [Header("멀티플레이 내 조작 권한 여부 (1인 테스트 중에는 true)")]
    [SerializeField] private bool canControlLocal = true;

    private PrisonerMovement movement;
    private InputAction moveAction;

    private void Awake()
    {
        movement = GetComponent<PrisonerMovement>();

        // 프로젝트 전체 액션(InputSystem_Actions)에서 "Player" 그룹의 "Move" 액션을 찾습니다
        if (InputSystem.actions != null)
        {
            moveAction = InputSystem.actions.FindAction("Player/Move");
        }

        if (moveAction == null)
        {
            Debug.LogWarning("[PrisonerInputController] 'Player/Move' 액션을 찾지 못했습니다. Edit > Project Settings > Input System Package에서 프로젝트 전체 액션이 지정돼 있는지 확인하세요.");
        }
    }

    private void Update()
    {
        if (movement == null)
        {
            return;
        }

        if (!canControlLocal || moveAction == null)
        {
            movement.SetMoveInput(Vector2.zero);
            return;
        }

        movement.SetMoveInput(moveAction.ReadValue<Vector2>());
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