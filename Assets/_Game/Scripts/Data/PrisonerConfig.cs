using UnityEngine;

[CreateAssetMenu(fileName = "Prisoner_DefaultConfig", menuName = "Game/Data/Prisoner Config")]
public class PrisonerConfig : ScriptableObject
{
    [Header("기본 능력치 설정")]
    [Min(1f)]
    public float maxHealth = 100f;

    [Min(0.1f)]
    public float moveSpeed = 5f;
}