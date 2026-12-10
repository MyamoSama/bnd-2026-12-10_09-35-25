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
        if (hasTriggeredQuotaReached || runQuotaState == null)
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