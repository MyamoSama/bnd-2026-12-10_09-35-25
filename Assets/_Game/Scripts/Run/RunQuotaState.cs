using System;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "State_RunQuota", menuName = "Game Data/Run Quota State")]
public class RunQuotaState : ScriptableObject, INotifyBindablePropertyChanged
{
    [Header("목표 할당량 설정 에셋")]
    [SerializeField] private QuotaConfig quotaConfig;

    [Header("현재 층 진행 상태 에셋")]
    [SerializeField] private FloorProgressState floorProgressState;

    [SerializeField, DontCreateProperty] private int currentQuota;

    public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;

    [CreateProperty]
    public int CurrentQuota
    {
        get => currentQuota;
        private set
        {
            int clampedValue = Mathf.Max(0, value);
            if (currentQuota == clampedValue)
            {
                return;
            }

            currentQuota = clampedValue;
            NotifyQuotaChanged(includeTargetQuota: false);
        }
    }

    [CreateProperty]
    public int TargetQuota
    {
        get
        {
            if (quotaConfig == null)
            {
                return 100;
            }

            int floor = floorProgressState != null ? floorProgressState.CurrentFloor : 1;
            return quotaConfig.GetTargetQuotaForFloor(floor);
        }
    }

    [CreateProperty]
    public string QuotaDisplayText => $"{CurrentQuota} / {TargetQuota}";

    public bool IsQuotaReached => CurrentQuota >= TargetQuota;

    public void ResetQuota()
    {
        currentQuota = 0;
        NotifyQuotaChanged(includeTargetQuota: true);
    }

    public void AddQuota(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        CurrentQuota += amount;
    }

    private void NotifyQuotaChanged(bool includeTargetQuota)
    {
        propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(nameof(CurrentQuota)));
        if (includeTargetQuota)
        {
            propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(nameof(TargetQuota)));
        }
        propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(nameof(QuotaDisplayText)));
    }
}