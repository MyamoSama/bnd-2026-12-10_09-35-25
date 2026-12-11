using System;
using UnityEngine;

public class RunQuotaWatcher : MonoBehaviour
{
    [Header("감시할 공용 할당량 상태 에셋")]
    [SerializeField] private RunQuotaState runQuotaState;

    public event Action OnQuotaReached;

    private bool hasTriggeredQuotaReached;

    private void OnEnable()
    {
        hasTriggeredQuotaReached = false;
    }

    private void Update()
    {
        // 목표 달성 여부를 판정하는 것은 권한이 있는 쪽(1인: 나, 온라인: 서버)만 합니다
        if (!RunAuthority.HasAuthority || hasTriggeredQuotaReached || runQuotaState == null)
        {
            return;
        }

        if (runQuotaState.IsQuotaReached)
        {
            hasTriggeredQuotaReached = true;
            OnQuotaReached?.Invoke();
        }
    }
}
