using UnityEngine;

public class RunQuotaGoalHandler : MonoBehaviour
{
    [Header("할당량 달성 감시기")]
    [SerializeField] private RunQuotaWatcher quotaWatcher;

    private void OnEnable()
    {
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
        Debug.Log("[RunQuotaGoalHandler] 목표 할당량을 달성했습니다! 탈출/다음 단계 전환 준비 완료.");
    }
}