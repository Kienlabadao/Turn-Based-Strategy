using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurnUI : MonoBehaviour {
    [SerializeField] private Button endTurnButton;
    [SerializeField] private TextMeshProUGUI turnNumberText;
    [SerializeField] private TextMeshProUGUI turnIndicatorText;
    [SerializeField] private Color yourTurnColor;
    [SerializeField] private Color otherTurnColor;

    private void Awake() {
        endTurnButton.onClick.AddListener(() => {
            TurnManager.Instance.EndTurn();
        });
    }

    private void Start() {
        TurnManager.Instance.OnTurnEnded += TurnManager_OnTurnEnded;

        UpdateVisual(
            TurnManager.Instance.GetTurnNumber(),
            TurnManager.Instance.IsPlayerTurn()
        );
    }

    private void OnDestroy() {
        TurnManager.Instance.OnTurnEnded -= TurnManager_OnTurnEnded;
    }

    private void TurnManager_OnTurnEnded(object sender, TurnManager.OnTurnEndedEventArgs e) {
        UpdateVisual(e.turnNumber, e.isPlayerTurn);
    }

    private void UpdateVisual(int turnNumber, bool isPlayerTurn) {
        turnNumberText.text = $"TURN {turnNumber}";

        if (isPlayerTurn) {
            endTurnButton.gameObject.SetActive(true);

            turnIndicatorText.text = $"Your Turn";
            turnIndicatorText.color = yourTurnColor;
        } else {
            endTurnButton.gameObject.SetActive(false);

            turnIndicatorText.text = $"Enemy Turn";
            turnIndicatorText.color = otherTurnColor;
        }
    }

    private void Show() {
        gameObject.SetActive(true);
    }

    private void Hide() {
        gameObject.SetActive(false);
    }
}
