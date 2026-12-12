using System;
using UnityEngine;

public class EnemyAIManager : MonoBehaviour {
    private enum State {
        WaitingForEnemyTurn,
        PrepareTurn,
        TakingTurn,
        Busy
    }

    private float stateTimer;
    private State state;

    private void Start() {
        TurnManager.Instance.OnTurnEnded += TurnManager_OnTurnEnded;

        if (!TurnManager.Instance.IsPlayerTurn()) {
            ChangeState(State.PrepareTurn);
        } else {
            state = State.WaitingForEnemyTurn;
        }
    }

    private void Update() {
        switch (state) {
            case State.WaitingForEnemyTurn:
                break;
            case State.PrepareTurn:
                stateTimer -= Time.deltaTime;

                if (stateTimer <= 0f) {
                    ChangeState(State.TakingTurn);
                }
                break;
            case State.TakingTurn:
                stateTimer -= Time.deltaTime;

                if (stateTimer <= 0f) {
                    ChangeState(State.Busy);
                }

                break;
            case State.Busy:
                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
    }

    private void OnDestroy() {
        TurnManager.Instance.OnTurnEnded -= TurnManager_OnTurnEnded;
    }

    private void TurnManager_OnTurnEnded(object sender, EventArgs e) {
        if (!TurnManager.Instance.IsPlayerTurn()) {
            ChangeState(State.PrepareTurn);
        }
    }

    private void ChangeState(State state) {
        this.state = state;

        switch (state) {
            case State.WaitingForEnemyTurn:
                TurnManager.Instance.EndTurn();

                break;
            case State.PrepareTurn:
                stateTimer = 2f;

                break;
            case State.TakingTurn:
                stateTimer = .5f;

                break;
            case State.Busy:
                if (!TryTakeEnemyAIAction(() => ChangeState(State.TakingTurn))) {
                    ChangeState(State.WaitingForEnemyTurn);
                }

                break;
        }
    }

    private bool TryTakeEnemyAIAction(Action onActionComplete) {
        foreach (Unit enemyUnit in UnitManager.Instance.GetEnemyUnitList()) {
            if (TryTakeEnemyAIAction(enemyUnit, onActionComplete)) {
                return true;
            }
        }

        return false;
    }

    private bool TryTakeEnemyAIAction(Unit enemyUnit, Action onActionComplete) {
        ActionSO selectedActionSO = GameReferences.GetGameReferencesSO().actionReferencesSO.spinActionSO;
        GridPosition actionGridPosition = enemyUnit.GetGridPosition();

        if (enemyUnit.IsValidActionGridPosition(selectedActionSO, actionGridPosition)) {
            return enemyUnit.TrySpendActionPointsToTakeAction(
                selectedActionSO,
                actionGridPosition,
                onActionComplete
            );
        } else {
            return false;
        }
    }
}
