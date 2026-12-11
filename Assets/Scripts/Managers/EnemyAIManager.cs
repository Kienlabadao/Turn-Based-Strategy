using System;
using UnityEngine;

public class EnemyAIManager : MonoBehaviour {
    private float timer;

    private void Start() {
        TurnManager.Instance.OnTurnEnded += TurnManager_OnTurnEnded;

        if (!TurnManager.Instance.IsPlayerTurn()) {
            StartEnemyTurn();
        }
    }

    private void Update() {
        if (TurnManager.Instance.IsPlayerTurn()) {
            return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0f) {
            TurnManager.Instance.EndTurn();
        }
    }

    private void OnDestroy() {
        TurnManager.Instance.OnTurnEnded -= TurnManager_OnTurnEnded;
    }

    private void TurnManager_OnTurnEnded(object sender, EventArgs e) {
        StartEnemyTurn();
    }

    private void StartEnemyTurn() {
        timer = 2f;
    }
}
