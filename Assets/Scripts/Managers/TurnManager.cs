using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class TurnManager : MonoBehaviour {
    public static TurnManager Instance { get; private set; }

    public event EventHandler<OnTurnEndedEventArgs> OnTurnEnded;
    public class OnTurnEndedEventArgs : EventArgs {
        public int roundNumber;
        public bool isPlayerTurn;
    }

    [SerializeField] private bool isStartingAsPlayerTurn = true;

    private int roundNumber = 1;
    private bool isPlayerTurn;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one TurnManager instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;

        isPlayerTurn = isStartingAsPlayerTurn;
    }

    public void EndTurn() {
        isPlayerTurn = !isPlayerTurn;

        if (isPlayerTurn == isStartingAsPlayerTurn) {
            roundNumber++;
        }

        OnTurnEnded?.Invoke(this, new OnTurnEndedEventArgs {
            roundNumber = roundNumber,
            isPlayerTurn = isPlayerTurn
        });
    }

    public int GetRoundNumber() {
        return roundNumber;
    }

    public bool IsPlayerTurn() {
        return isPlayerTurn;
    }
}
