using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FloorTransitionController : MonoBehaviour
{
    [Header("연결 참조")]
    [SerializeField] private RunStateController runStateController;
    [SerializeField] private FloorProgressState floorProgressState;
    [SerializeField] private RunQuotaState runQuotaState;
    [SerializeField] private PrisonerMovement prisonerMovement;
    [SerializeField] private PrisonerInputController prisonerInputController;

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
        if (phase != RunPhase.FloorCleared || isTransitioning)
        {
            return;
        }

        StartCoroutine(TransitionToNextFloorRoutine());
    }

    private IEnumerator TransitionToNextFloorRoutine()
    {
        isTransitioning = true;
        if (prisonerInputController != null)
        {
            prisonerInputController.SetCanControlLocal(false);
        }

        if (prisonerMovement != null)
        {
            prisonerMovement.SetCanMove(false);
        }

        yield return new WaitForSeconds(transitionDelaySeconds);

        if (floorProgressState != null)
        {
            floorProgressState.AdvanceToNextFloor();
        }

        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex, LoadSceneMode.Single);
    }
}