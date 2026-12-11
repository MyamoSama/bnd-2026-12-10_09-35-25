using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 지금 씬에 존재하는 모든 수감자(플레이어)의 "명단"입니다.
/// 다른 스크립트가 플레이어를 직접 연결(드래그)하지 않아도 이 명단으로 찾을 수 있습니다.
/// 1인 테스트에서는 명단에 1명, 멀티플레이에서는 최대 4명이 들어갑니다.
/// </summary>
public static class PrisonerRegistry
{
    private static readonly List<PrisonerState> prisoners = new List<PrisonerState>();

    /// <summary>현재 등록된 모든 수감자 (살아있는 사람과 죽은 사람 모두)</summary>
    public static IReadOnlyList<PrisonerState> All => prisoners;

    /// <summary>이 PC에서 직접 조작하는 수감자 (카메라 추적, HUD 표시 등에 사용)</summary>
    public static PrisonerState Local { get; private set; }

    public static event Action<PrisonerState> OnRegistered;
    public static event Action<PrisonerState> OnUnregistered;

    // 에디터에서 Play를 누를 때마다 명단을 비웁니다 (이전 플레이의 찌꺼기 방지)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlayStart()
    {
        prisoners.Clear();
        Local = null;
        OnRegistered = null;
        OnUnregistered = null;
    }

    public static void Register(PrisonerState prisoner)
    {
        if (prisoner == null || prisoners.Contains(prisoner))
        {
            return;
        }

        prisoners.Add(prisoner);

        if (prisoner.IsLocalPlayer && Local == null)
        {
            Local = prisoner;
        }

        OnRegistered?.Invoke(prisoner);
    }

    public static void Unregister(PrisonerState prisoner)
    {
        if (prisoner == null || !prisoners.Remove(prisoner))
        {
            return;
        }

        if (Local == prisoner)
        {
            Local = null;
            foreach (PrisonerState other in prisoners)
            {
                if (other != null && other.IsLocalPlayer)
                {
                    Local = other;
                    break;
                }
            }
        }

        OnUnregistered?.Invoke(prisoner);
    }
}
