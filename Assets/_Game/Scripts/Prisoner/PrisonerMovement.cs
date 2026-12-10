using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PrisonerMovement : MonoBehaviour
{
    [Header("기본 설정 데이터 연결")]
    [SerializeField] private PrisonerConfig config;

    private Rigidbody2D rb2d;
    private Vector2 desiredMoveDirection;
    private float speedMultiplier = 1f;
    private bool canMove = true;

    public float BaseMoveSpeed => config != null ? config.moveSpeed : 5f;
    public float CurrentMoveSpeed => canMove ? BaseMoveSpeed * Mathf.Max(0f, speedMultiplier) : 0f;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.gravityScale = 0f;
        rb2d.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        if (!canMove || desiredMoveDirection.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        Vector2 normalizedDirection = desiredMoveDirection.normalized;
        Vector2 targetPosition = rb2d.position + normalizedDirection * CurrentMoveSpeed * Time.fixedDeltaTime;
        rb2d.MovePosition(targetPosition);
    }

    public void SetMoveInput(Vector2 moveDirection)
    {
        desiredMoveDirection = moveDirection;
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Max(0f, multiplier);
    }

    public void SetCanMove(bool movable)
    {
        canMove = movable;

        if (!canMove)
        {
            desiredMoveDirection = Vector2.zero;
        }
    }
}