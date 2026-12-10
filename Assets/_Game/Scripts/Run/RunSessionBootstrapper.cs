using UnityEngine;

public class RunSessionBootstrapper : MonoBehaviour
{
    private static bool hasInitializedInSession;

    [Header("새 런 시작 시 초기화할 상태 에셋")]
    [SerializeField] private FloorProgressState floorProgressState;
    [SerializeField] private RunQuotaState runQuotaState;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSessionFlagOnPlayStart()
    {
        hasInitializedInSession = false;
    }

    private void Awake()
    {
        if (hasInitializedInSession)
        {
            return;
        }

        hasInitializedInSession = true;

        if (floorProgressState != null)
        {
            floorProgressState.ResetToFirstFloor();
        }

        if (runQuotaState != null)
        {
            runQuotaState.ResetQuota();
        }
    }
}