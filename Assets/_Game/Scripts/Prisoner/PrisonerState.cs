using System;
using UnityEngine;

public class PrisonerState : MonoBehaviour
{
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
        CurrentHealth = MaxHealth;
        CollectedAmount = 0;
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