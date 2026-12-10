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
            escapeZoneController.OnPrisonerEnteredEscape += HandlePrisonerEnteredEscape;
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
            escapeZoneController.OnPrisonerEnteredEscape -= HandlePrisonerEnteredEscape;
        }
    }

    private void HandleQuotaReached()
    {
        if (currentPhase == RunPhase.InProgress)
        {
            SetPhase(RunPhase.QuotaCompleted);
            Debug.Log("[RunStateController] 상태 변경: QuotaCompleted");
        }
    }

    private void HandlePrisonerEnteredEscape(PrisonerState prisonerState)
    {
        if (currentPhase == RunPhase.FloorCleared)
        {
            return;
        }

        SetPhase(RunPhase.FloorCleared);
        Debug.Log($"[RunStateController] 상태 변경: FloorCleared (진입자: {prisonerState.name})");
    }

    private void SetPhase(RunPhase nextPhase)
    {
        currentPhase = nextPhase;
        OnRunPhaseChanged?.Invoke(currentPhase);
    }
}