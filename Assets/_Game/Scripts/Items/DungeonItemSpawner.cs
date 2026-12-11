using System.Collections.Generic;
using UnityEngine;

public class DungeonItemSpawner : MonoBehaviour
{
    [Header("프리팹 및 공용 상태 연결")]
    [SerializeField] private DungeonItemPickup itemPickupPrefab;
    [SerializeField] private RunQuotaState runQuotaState;

    [Header("스폰 가능한 아이템 데이터 목록")]
    [SerializeField] private List<DungeonItemData> spawnableItems = new List<DungeonItemData>();

    [Header("아이템이 생성될 후보 위치 목록")]
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();

    [Header("한 층당 생성할 아이템 개수")]
    [Min(1)]
    [SerializeField] private int spawnCount = 3;

    private void Start()
    {
        SpawnItemsForFloor();
    }

    public void SpawnItemsForFloor()
    {
        // 아이템을 무작위로 만드는 것은 권한이 있는 쪽(1인: 나, 온라인: 서버)만 합니다.
        // 모든 PC가 각자 만들면 사람마다 아이템 위치가 달라지기 때문입니다.
        if (!RunAuthority.HasAuthority)
        {
            return;
        }

        if (itemPickupPrefab == null || spawnableItems.Count == 0 || spawnPoints.Count == 0)
        {
            Debug.LogWarning("[DungeonItemSpawner] 프리팹, 아이템 데이터, 또는 스폰 위치가 비어 있습니다.");
            return;
        }

        List<Transform> availablePoints = new List<Transform>(spawnPoints);
        int actualSpawnCount = Mathf.Min(spawnCount, availablePoints.Count);

        for (int i = 0; i < actualSpawnCount; i++)
        {
            int pointIndex = Random.Range(0, availablePoints.Count);
            Transform chosenPoint = availablePoints[pointIndex];
            availablePoints.RemoveAt(pointIndex);

            DungeonItemData chosenData = spawnableItems[Random.Range(0, spawnableItems.Count)];
            DungeonItemPickup spawnedItem = Instantiate(itemPickupPrefab, chosenPoint.position, Quaternion.identity, transform);
            spawnedItem.Initialize(chosenData, runQuotaState);
        }
    }
}
