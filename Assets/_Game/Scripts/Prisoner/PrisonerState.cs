using System;
using UnityEngine;

public class PrisonerState : MonoBehaviour
{
    // static = 씬이 바뀌어도 사라지지 않는 "임시 보관함"
    private static bool hasSavedState;
    private static float savedHealth;
    private static int savedCollectedAmount;

    // 게임을 시작할 때마다 보관함을 비웁니다 (이전 플레이의 값이 남지 않게)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlayStart()
    {
        ResetCarryOver();
    }

    // 새 런을 시작할 때(예: 사망 후 재시작) 이 함수를 부르면 보관함이 비워집니다
    public static void ResetCarryOver()
    {
        hasSavedState = false;
        savedHealth = 0f;
        savedCollectedAmount = 0;
    }

    [Header("기본 설정 데이터 연결")]
    [SerializeField] private PrisonerConfig config;

    [Header("플레이어 식별 및 개인 목표")]
    [Min(0)]
    [SerializeField] private int playerSlotIndex = 0;

    [Min(0)]
    [SerializeField] private int quotaTargetAmount = 100;

    public int PlayerSlotIndex => playerSlotIndex;
    public int QuotaTargetAmount => quotaTargetAmount;
    public float MaxHealth => config != null ? config.maxHealth : 100f;
    public float CurrentHealth { get; private set; }
    public int CollectedAmount { get; private set; }

    public event Action<PrisonerState> OnStateChanged;

    private void Awake()
    {
        if (hasSavedState)
        {
            CurrentHealth = Mathf.Clamp(savedHealth, 0f, MaxHealth);
            CollectedAmount = savedCollectedAmount;
        }
        else
        {
            CurrentHealth = MaxHealth;
            CollectedAmount = 0;
        }

        Debug.Log($"[PrisonerState] 시작: 체력 {CurrentHealth}, 수집량 {CollectedAmount}");
    }

    // 층이 바뀌어 이 오브젝트가 사라지기 직전에 현재 값을 보관함에 저장합니다
    private void OnDisable()
    {
        hasSavedState = true;
        savedHealth = CurrentHealth;
        savedCollectedAmount = CollectedAmount;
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
        if (damage <= 0f)
        {
            return;
        }

        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0f, MaxHealth);
        OnStateChanged?.Invoke(this);
    }

    public void RestoreHealth(float amount)
    {
        if (amount <= 0f)
        {
            return;
        }

        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, MaxHealth);
        OnStateChanged?.Invoke(this);
    }
}