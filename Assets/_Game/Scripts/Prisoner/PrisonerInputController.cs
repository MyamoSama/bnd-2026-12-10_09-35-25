using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PrisonerMovement))]
public class PrisonerInputController : MonoBehaviour
{
    [Header("조작 허용 여부 (층 전환 연출 등에서 잠글 때 사용)")]
    [SerializeField] private bool canControlLocal = true;

    private PrisonerMovement movement;
    private PrisonerState prisonerState;
    private PlayerInput playerInput;
    private InputAction moveAction;

    // PrisonerState가 없으면(테스트용 오브젝트) 내 캐릭터로 취급합니다
    private bool IsLocalPlayer => prisonerState == null || prisonerState.IsLocalPlayer;
    private bool IsDead => prisonerState != null && prisonerState.IsDead;

    private void Awake()
    {
        movement = GetComponent<PrisonerMovement>();
        prisonerState = GetComponent<PrisonerState>();
        playerInput = GetComponent<PlayerInput>();
    }

    // PlayerInput이 준비를 마친 뒤에 입력을 찾기 위해 Start에서 처리합니다
    private void Start()
    {
        if (!IsLocalPlayer)
        {
            // 다른 사람의 캐릭터: 이 PC의 키보드/패드를 읽지 않도록 입력을 끕니다
            if (playerInput != null)
            {
                playerInput.enabled = false;
            }

            return;
        }

        moveAction = FindMoveAction();

        if (moveAction == null)
        {
            Debug.LogWarning("[PrisonerInputController] 'Player/Move' 액션을 찾지 못했습니다. Player Input 컴포넌트의 Actions 칸에 InputSystem_Actions가 연결돼 있는지 확인하세요.");
        }
    }

    private InputAction FindMoveAction()
    {
        InputActionAsset actionAsset = playerInput != null ? playerInput.actions : null;

        if (actionAsset == null)
        {
            // Player Input이 없거나 Actions가 비어 있으면, 임시로 프로젝트 전체 액션을 사용합니다 (1인용으로만 안전)
            Debug.LogWarning("[PrisonerInputController] 이 캐릭터에 Player Input 컴포넌트(또는 Actions 연결)가 없어 프로젝트 전체 액션을 임시로 사용합니다. 멀티플레이 전에 Prisoner_Player 프리팹에 Player Input을 추가하세요.");
            actionAsset = InputSystem.actions;
        }

        if (actionAsset == null)
        {
            return null;
        }

        InputAction action = actionAsset.FindAction("Player/Move");
        if (action != null && !action.enabled)
        {
            action.Enable();
        }

        return action;
    }

    private void Update()
    {
        if (movement == null)
        {
            return;
        }

        if (!canControlLocal || !IsLocalPlayer || IsDead || moveAction == null)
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
