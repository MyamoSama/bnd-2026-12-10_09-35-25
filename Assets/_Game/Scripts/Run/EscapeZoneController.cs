using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EscapeZoneController : MonoBehaviour
{
    [Header("목표 달성 감시기")]
    [SerializeField] private RunQuotaWatcher quotaWatcher;

    [Header("탈출 구역 비주얼 오브젝트 (선택)")]
    [SerializeField] private GameObject zoneVisualRoot;

    public event Action<PrisonerState> OnPrisonerEnteredEscape;

    private Collider2D triggerCollider;
    private bool isUnlocked;
    private bool hasCompletedEscape;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
        triggerCollider.isTrigger = true;
        SetUnlocked(false);
    }

    private void OnEnable()
    {
        hasCompletedEscape = false;

        if (quotaWatcher != null)
        {
            quotaWatcher.OnQuotaReached += HandleQuotaReached;
        }
    }

    private void OnDisable()
    {
        if (quotaWatcher != null)
        {
            quotaWatcher.OnQuotaReached -= HandleQuotaReached;
        }
    }

    private void HandleQuotaReached()
    {
        SetUnlocked(true);
    }

    private void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        if (triggerCollider != null)
        {
            triggerCollider.enabled = isUnlocked;
        }

        if (zoneVisualRoot != null)
        {
            zoneVisualRoot.SetActive(isUnlocked);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isUnlocked || hasCompletedEscape)
        {
            return;
        }

        PrisonerState prisonerState = other.GetComponentInParent<PrisonerState>();
        if (prisonerState == null)
        {
            return;
        }

        hasCompletedEscape = true;
        Debug.Log("[EscapeZoneController] 수감자가 탈출 구역에 진입했습니다!");
        OnPrisonerEnteredEscape?.Invoke(prisonerState);
    }
}