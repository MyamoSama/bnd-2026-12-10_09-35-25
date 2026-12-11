using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 층(씬)이 바뀌어도 플레이어별 체력/수집량을 이어가기 위한 "임시 보관함"입니다.
/// 플레이어 번호(playerSlotIndex)별로 따로 보관하므로 1명이든 4명이든 서로 섞이지 않습니다.
///
/// 온라인으로 확장할 때는 이 보관함을 "서버가 들고 있는 플레이어별 데이터"로 교체하면 됩니다.
/// (그래서 PrisonerState는 이 클래스만 거치고, 보관 방식은 모릅니다.)
/// </summary>
public static class PrisonerCarryOverStore
{
    private struct Entry
    {
        public float health;
        public int collectedAmount;
    }

    private static readonly Dictionary<int, Entry> entries = new Dictionary<int, Entry>();

    // 에디터에서 Play를 누를 때마다 보관함을 비웁니다
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlayStart()
    {
        ResetAll();
    }

    /// <summary>새 런을 시작할 때(예: 전원 사망 후 재시작) 호출하면 모든 플레이어의 보관 값이 지워집니다.</summary>
    public static void ResetAll()
    {
        entries.Clear();
    }

    public static void Save(int slotIndex, float health, int collectedAmount)
    {
        entries[slotIndex] = new Entry { health = health, collectedAmount = collectedAmount };
    }

    public static bool TryLoad(int slotIndex, out float health, out int collectedAmount)
    {
        if (entries.TryGetValue(slotIndex, out Entry entry))
        {
            health = entry.health;
            collectedAmount = entry.collectedAmount;
            return true;
        }

        health = 0f;
        collectedAmount = 0;
        return false;
    }
}
