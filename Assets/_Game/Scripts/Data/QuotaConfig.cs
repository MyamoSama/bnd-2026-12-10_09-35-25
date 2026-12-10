using UnityEngine;

[CreateAssetMenu(fileName = "Quota_DefaultConfig", menuName = "Game Data/Quota Config")]
public class QuotaConfig : ScriptableObject
{
    [Header("1층 기본 목표 할당량")]
    [Min(1)]
    [SerializeField] private int baseTargetQuota = 100;

    [Header("층당 목표 할당량 증가량")]
    [Min(0)]
    [SerializeField] private int quotaIncreasePerFloor = 50;

    public int TargetQuota => baseTargetQuota;

    public int GetTargetQuotaForFloor(int floorNumber)
    {
        int safeFloor = Mathf.Max(1, floorNumber);
        return baseTargetQuota + (safeFloor - 1) * quotaIncreasePerFloor;
    }
}