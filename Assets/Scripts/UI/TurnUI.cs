using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurnUI : MonoBehaviour {
    [SerializeField] private Button endTurnButton;
    [SerializeField] private TextMeshProUGUI turnNumberText;

    private void Awake() {
        endTurnButton.onClick.AddListener(() => {
            TurnManager.Instance.EndTurn();
        });
    }

    private void Start() {
        TurnManager.Instance.OnNewTurn += TurnManager_OnNewTurn;

        UpdateTurn(TurnManager.Instance.GetTurnNumber());
    }

    private void OnDestroy() {
        TurnManager.Instance.OnNewTurn -= TurnManager_OnNewTurn;
    }

    private void TurnManager_OnNewTurn(object sender, TurnManager.OnNewTurnEventArgs e) {
        UpdateTurn(e.turnNumber);
    }

    private void UpdateTurn(int turnNumber) {
        turnNumberText.text = $"TURN {turnNumber}";
    }

    private void Show() {
        gameObject.SetActive(true);
    }

    private void Hide() {
        gameObject.SetActive(false);
    }
}
