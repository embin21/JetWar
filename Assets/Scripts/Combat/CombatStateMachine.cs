using UnityEngine;

public enum PlayerState { Idle, Move, Attack, Dash, Hitstun, Block, Dead }

public class CombatStateMachine : MonoBehaviour
{
    public PlayerState CurrentState { get; private set; } = PlayerState.Idle;
    private float stateTimer;

    public void ChangeState(PlayerState newState, float duration = 0f)
    {
        if (CurrentState == PlayerState.Dead) return;
        CurrentState = newState;
        stateTimer = duration;
    }

    private void Update()
    {
        if (stateTimer <= 0f) return;
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f && (CurrentState == PlayerState.Attack || CurrentState == PlayerState.Hitstun || CurrentState == PlayerState.Dash))
        {
            ChangeState(PlayerState.Idle);
        }
    }

    public bool CanAct() => CurrentState == PlayerState.Idle || CurrentState == PlayerState.Move;
}
