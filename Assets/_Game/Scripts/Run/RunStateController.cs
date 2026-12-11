using System;
using UnityEngine;

public enum RunPhase
{
    InProgress,
    QuotaCompleted,
    FloorCleared
}

public class RunStateController : MonoBehaviour
{
    [Header("감시 및 탈출 구역 연결")]
    [SerializeField] private RunQuotaWatcher quotaWatcher;
    [SerializeField] private EscapeZoneController escapeZoneController;

    [Header("현재 런 단계")]
    [SerializeField] private RunPhase currentPhase = RunPhase.InProgress;

    public RunPhase CurrentPhase => currentPhase;
    public event Action<RunPhase> OnRunPhaseChanged;

    private void OnEnable()
    {
        SetPhase(RunPhase.InProgress);

        if (quotaWatcher != null)
        {
            quotaWatcher.OnQuotaReached += HandleQuotaReached;
        }

        if (escapeZoneController != null)
        {
            escapeZoneController.OnAllPrisonersEscaped += HandleAllPrisonersEscaped;
        }
    }

    private void OnDisable()
    {
        if (quotaWatcher != null)
        {
            quotaWatcher.OnQuotaReached -= HandleQuotaReached;
        }

        if (escapeZoneController != null)
        {
            escapeZoneController.OnAllPrisonersEscaped -= HandleAllPrisonersEscaped;
        }
    }

    // 런 단계를 바꾸는 것은 권한이 있는 쪽만 합니다.
    // 온라인에서는 여기서 바뀐 단계를 다른 플레이어에게 전달(동기화)하게 됩니다.
    private void HandleQuotaReached()
    {
        if (!RunAuthority.HasAuthority)
        {
            return;
        }

        if (currentPhase == RunPhase.InProgress)
        {
            SetPhase(RunPhase.QuotaCompleted);
            Debug.Log("[RunStateController] 상태 변경: QuotaCompleted");
        }
    }

    private void HandleAllPrisonersEscaped()
    {
        if (!RunAuthority.HasAuthority || currentPhase == RunPhase.FloorCleared)
        {
            return;
        }

        SetPhase(RunPhase.FloorCleared);
        Debug.Log("[RunStateController] 상태 변경: FloorCleared");
    }

    private void SetPhase(RunPhase nextPhase)
    {
        currentPhase = nextPhase;
        OnRunPhaseChanged?.Invoke(currentPhase);
    }
}
