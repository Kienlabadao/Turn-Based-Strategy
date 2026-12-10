using System;
using UnityEngine;

public class TurnManager : MonoBehaviour {
    public static TurnManager Instance { get; private set; }

    public event EventHandler<OnTurnEndedEventArgs> OnTurnEnded;
    public class OnTurnEndedEventArgs : EventArgs {
        public int turnNumber;
        public bool isPlayerTurn;
    }

    private int turnNumber = 1;
    private bool isPlayerTurn = true;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one TurnManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void EndTurn() {
        isPlayerTurn = !isPlayerTurn;
        turnNumber++;

        OnTurnEnded?.Invoke(this, new OnTurnEndedEventArgs {
            turnNumber = turnNumber,
            isPlayerTurn = isPlayerTurn
        });
    }

    public int GetTurnNumber() {
        return turnNumber;
    }

    public bool IsPlayerTurn() {
        return isPlayerTurn;
    }
}
