using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FloorTransitionController : MonoBehaviour
{
    [Header("연결 참조")]
    [SerializeField] private RunStateController runStateController;
    [SerializeField] private FloorProgressState floorProgressState;
    [SerializeField] private RunQuotaState runQuotaState;

    [Header("전환 연출 대기 시간 (초)")]
    [Min(0f)]
    [SerializeField] private float transitionDelaySeconds = 1.0f;

    private bool isTransitioning;

    private void OnEnable()
    {
        isTransitioning = false;

        if (runQuotaState != null)
        {
            runQuotaState.ResetQuota();
        }

        if (runStateController != null)
        {
            runStateController.OnRunPhaseChanged += HandleRunPhaseChanged;
        }
    }

    private void OnDisable()
    {
        if (runStateController != null)
        {
            runStateController.OnRunPhaseChanged -= HandleRunPhaseChanged;
        }
    }

    private void HandleRunPhaseChanged(RunPhase phase)
    {
        // 층을 넘길지 결정하고 실행하는 것은 권한이 있는 쪽(1인: 나, 온라인: 서버)만 합니다
        if (!RunAuthority.HasAuthority || phase != RunPhase.FloorCleared || isTransitioning)
        {
            return;
        }

        StartCoroutine(TransitionToNextFloorRoutine());
    }

    private IEnumerator TransitionToNextFloorRoutine()
    {
        isTransitioning = true;

        // 씬에 있는 모든 플레이어의 입력과 이동을 잠급니다 (1명이든 4명이든 같은 코드)
        for (int i = 0; i < PrisonerRegistry.All.Count; i++)
        {
            PrisonerState prisoner = PrisonerRegistry.All[i];
            if (prisoner != null)
            {
                prisoner.SetControlLocked(true);
            }
        }

        yield return new WaitForSeconds(transitionDelaySeconds);

        if (floorProgressState != null)
        {
            floorProgressState.AdvanceToNextFloor();
        }

        // 온라인에서는 이 한 줄을 "호스트가 네트워크 씬 매니저로 로드"하는 코드로 교체합니다
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex, LoadSceneMode.Single);
    }
}
