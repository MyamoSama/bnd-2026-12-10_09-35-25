using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EscapeZoneController : MonoBehaviour
{
    [Header("목표 달성 감시기")]
    [SerializeField] private RunQuotaWatcher quotaWatcher;

    [Header("탈출 구역 비주얼 오브젝트 (선택)")]
    [SerializeField] private GameObject zoneVisualRoot;

    /// <summary>살아있는 모든 수감자가 탈출 구역 안에 모였을 때 한 번 발생합니다.</summary>
    public event Action OnAllPrisonersEscaped;

    private Collider2D triggerCollider;
    private readonly HashSet<PrisonerState> prisonersInside = new HashSet<PrisonerState>();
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
        prisonersInside.Clear();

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

        if (!isUnlocked)
        {
            prisonersInside.Clear();
        }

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
        PrisonerState prisonerState = other.GetComponentInParent<PrisonerState>();
        if (prisonerState != null)
        {
            prisonersInside.Add(prisonerState);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PrisonerState prisonerState = other.GetComponentInParent<PrisonerState>();
        if (prisonerState != null)
        {
            prisonersInside.Remove(prisonerState);
        }
    }

    private void FixedUpdate()
    {
        // 탈출 성공을 판정하는 것은 권한이 있는 쪽(1인: 나, 온라인: 서버)만 합니다
        if (!RunAuthority.HasAuthority || !isUnlocked || hasCompletedEscape)
        {
            return;
        }

        if (AreAllLivingPrisonersInside())
        {
            hasCompletedEscape = true;
            Debug.Log("[EscapeZoneController] 살아있는 모든 수감자가 탈출 구역에 모였습니다!");
            OnAllPrisonersEscaped?.Invoke();
        }
    }

    // 죽은 수감자(시체)는 살아있는 일행을 따라오므로, 탈출 조건에서 제외합니다
    private bool AreAllLivingPrisonersInside()
    {
        bool anyLiving = false;

        for (int i = 0; i < PrisonerRegistry.All.Count; i++)
        {
            PrisonerState prisoner = PrisonerRegistry.All[i];
            if (prisoner == null || prisoner.IsDead)
            {
                continue;
            }

            anyLiving = true;

            if (!prisonersInside.Contains(prisoner))
            {
                return false;
            }
        }

        return anyLiving;
    }
}
