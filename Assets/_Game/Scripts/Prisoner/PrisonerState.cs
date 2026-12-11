using System;
using UnityEngine;

public class PrisonerState : MonoBehaviour
{
    [Header("기본 설정 데이터 연결")]
    [SerializeField] private PrisonerConfig config;

    [Header("플레이어 식별")]
    [Tooltip("플레이어 번호. 멀티플레이에서는 플레이어마다 0, 1, 2, 3으로 다르게 부여합니다.")]
    [Min(0)]
    [SerializeField] private int playerSlotIndex = 0;

    [Tooltip("이 PC에서 직접 조작하는 캐릭터인가? 1인 테스트에서는 true. 온라인에서는 '내 캐릭터일 때만 true'로 정해집니다.")]
    [SerializeField] private bool isLocalPlayer = true;

    [Header("개인 목표 (현재는 사용하지 않음)")]
    [Min(0)]
    [SerializeField] private int quotaTargetAmount = 100;

    public int PlayerSlotIndex => playerSlotIndex;
    public bool IsLocalPlayer => isLocalPlayer;
    public int QuotaTargetAmount => quotaTargetAmount;
    public float MaxHealth => config != null ? config.maxHealth : 100f;
    public float CurrentHealth { get; private set; }
    public int CollectedAmount { get; private set; }

    // 체력이 0이면 사망(시체) 상태입니다. 되살리면 다시 체력이 생기므로 별도 변수가 필요 없습니다.
    public bool IsDead => CurrentHealth <= 0f;
    public bool IsAlive => !IsDead;

    public event Action<PrisonerState> OnStateChanged;
    public event Action<PrisonerState> OnDied;

    private void Awake()
    {
        // 이전 층에서 이어받을 값이 있으면 그 값으로, 없으면 처음 값으로 시작합니다
        if (PrisonerCarryOverStore.TryLoad(playerSlotIndex, out float savedHealth, out int savedCollectedAmount))
        {
            CurrentHealth = Mathf.Clamp(savedHealth, 0f, MaxHealth);
            CollectedAmount = savedCollectedAmount;
        }
        else
        {
            CurrentHealth = MaxHealth;
            CollectedAmount = 0;
        }

        Debug.Log($"[PrisonerState] 시작: 플레이어 {playerSlotIndex}, 체력 {CurrentHealth}, 수집량 {CollectedAmount}");
    }

    private void OnEnable()
    {
        PrisonerRegistry.Register(this);
    }

    // 층이 바뀌어 이 오브젝트가 사라지기 직전에 현재 값을 보관함에 저장합니다
    private void OnDisable()
    {
        PrisonerRegistry.Unregister(this);
        PrisonerCarryOverStore.Save(playerSlotIndex, CurrentHealth, CollectedAmount);
    }

    public void SetQuotaTarget(int newTargetAmount)
    {
        quotaTargetAmount = Mathf.Max(0, newTargetAmount);
        OnStateChanged?.Invoke(this);
    }

    public void AddCollectedAmount(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        CollectedAmount += amount;
        OnStateChanged?.Invoke(this);
    }

    public void ApplyDamage(float damage)
    {
        if (damage <= 0f || IsDead)
        {
            return;
        }

        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0f, MaxHealth);
        OnStateChanged?.Invoke(this);

        if (IsDead)
        {
            OnDied?.Invoke(this);
        }
    }

    public void RestoreHealth(float amount)
    {
        // 죽은 사람은 일반 회복이 아니라 Revive로만 되살릴 수 있습니다
        if (amount <= 0f || IsDead)
        {
            return;
        }

        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, MaxHealth);
        OnStateChanged?.Invoke(this);
    }

    /// <summary>죽은 상태일 때만 되살립니다. healthRatio는 되살아난 직후 체력 비율(0~1)입니다.</summary>
    public void Revive(float healthRatio = 0.5f)
    {
        if (!IsDead)
        {
            return;
        }

        CurrentHealth = Mathf.Min(MaxHealth, Mathf.Max(1f, MaxHealth * Mathf.Clamp01(healthRatio)));
        OnStateChanged?.Invoke(this);
    }

    /// <summary>이 수감자의 입력과 이동을 한꺼번에 잠그거나 풉니다 (층 전환 연출 등에 사용).</summary>
    public void SetControlLocked(bool locked)
    {
        PrisonerInputController inputController = GetComponent<PrisonerInputController>();
        if (inputController != null)
        {
            inputController.SetCanControlLocal(!locked);
        }

        PrisonerMovement movement = GetComponent<PrisonerMovement>();
        if (movement != null)
        {
            movement.SetCanMove(!locked);
        }
    }
}
