using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DungeonItemPickup : MonoBehaviour
{
    [Header("이 아이템이 가진 원본 데이터")]
    [SerializeField] private DungeonItemData itemData;

    [Header("공용 할당량 상태 에셋")]
    [SerializeField] private RunQuotaState runQuotaState;

    [Header("월드 스프라이트 렌더러 (선택)")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Collider2D pickupCollider;
    private bool isCollected;

    private void Awake()
    {
        pickupCollider = GetComponent<Collider2D>();
        pickupCollider.isTrigger = true;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        ApplyItemVisual();
    }

    public void Initialize(DungeonItemData data, RunQuotaState quotaState)
    {
        itemData = data;
        runQuotaState = quotaState;
        isCollected = false;
        ApplyItemVisual();
    }

    private void ApplyItemVisual()
    {
        if (spriteRenderer != null && itemData != null && itemData.WorldSprite != null)
        {
            spriteRenderer.sprite = itemData.WorldSprite;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[Pickup] 충돌 감지: {other.name}, itemData={(itemData != null ? itemData.name : "NULL")}");

        if (isCollected || itemData == null)
        {
            return;
        }

        PrisonerState prisonerState = other.GetComponentInParent<PrisonerState>();
        if (prisonerState == null)
        {
            Debug.LogWarning($"[Pickup] {other.name}에서 PrisonerState를 찾지 못했습니다.");
            return;
        }

        isCollected = true;
        prisonerState.AddCollectedAmount(itemData.QuotaValue);

        if (runQuotaState != null)
        {
            runQuotaState.AddQuota(itemData.QuotaValue);
        }

        Destroy(gameObject);
    }
}