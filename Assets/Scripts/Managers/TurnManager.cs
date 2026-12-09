using System;
using UnityEngine;

public class TurnManager : MonoBehaviour {
    public static TurnManager Instance { get; private set; }

    public event EventHandler<OnNewTurnEventArgs> OnNewTurn;
    public class OnNewTurnEventArgs : EventArgs {
        public int turnNumber;
    }

    private int turnNumber = 1;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one TurnManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void EndTurn() {
        turnNumber++;

        OnNewTurn?.Invoke(this, new OnNewTurnEventArgs {
            turnNumber = turnNumber
        });
    }

    public int GetTurnNumber() {
        return turnNumber;
    }
}
