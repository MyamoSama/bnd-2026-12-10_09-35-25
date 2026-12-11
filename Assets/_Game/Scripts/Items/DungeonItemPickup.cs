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
        // 줍기 판정과 할당량 가산은 권한이 있는 쪽(1인: 나, 온라인: 서버)만 합니다.
        // 두 명이 동시에 같은 아이템에 닿아도 먼저 처리된 한 명만 가져가도록 isCollected로 막습니다.
        if (!RunAuthority.HasAuthority || isCollected || itemData == null)
        {
            return;
        }

        PrisonerState prisonerState = other.GetComponentInParent<PrisonerState>();
        if (prisonerState == null || prisonerState.IsDead)
        {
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
