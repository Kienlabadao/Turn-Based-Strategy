using TMPro;
using UnityEngine;

public class UnitWorldUI : MonoBehaviour {
    [SerializeField] private Unit unit;
    [SerializeField] private HealthBarUI healthBarUI;
    [SerializeField] private TextMeshProUGUI actionPointsText;

    private HealthSystem healthSystem;

    private void Awake() {
        healthSystem = unit.GetComponent<HealthSystem>();

        unit.OnActionPointsChanged += Unit_OnActionPointsChanged;
        BaseAction.OnAnyActionStarted += BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted += BaseAction_OnAnyActionCompleted;
        healthSystem.OnDamaged += HealthSystem_OnDamaged;
        healthSystem.OnHealed += HealthSystem_OnHealed;
        healthSystem.OnReset += HealthSystem_OnReset;
    }

    private void Start() {
        TurnManager.Instance.OnTurnEnded += TurnManager_OnTurnEnded;

        UpdateActionPointsText(unit.GetActionPoints());
        UpdateActionPointsVisibility(
            TurnManager.Instance.IsPlayerTurn() != unit.IsEnemy()
        );
    }

    private void OnDestroy() {
        TurnManager.Instance.OnTurnEnded -= TurnManager_OnTurnEnded;
        BaseAction.OnAnyActionStarted -= BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted -= BaseAction_OnAnyActionCompleted;
        unit.OnActionPointsChanged -= Unit_OnActionPointsChanged;
        healthSystem.OnDamaged -= HealthSystem_OnDamaged;
        healthSystem.OnHealed -= HealthSystem_OnHealed;
        healthSystem.OnReset -= HealthSystem_OnReset;
    }

    private void HealthSystem_OnReset(object sender, System.EventArgs e) {
        healthBarUI.ResetBar();
    }

    private void HealthSystem_OnDamaged(object sender, System.EventArgs e) {
        healthBarUI.UpdateBar();
    }

    private void HealthSystem_OnHealed(object sender, System.EventArgs e) {
        healthBarUI.UpdateBar();
    }

    private void BaseAction_OnAnyActionStarted(
        object sender,
        BaseAction.OnAnyActionStartedEventArgs e
    ) {
        switch (sender) {
            case ShootAction _:
                Hide();

                break;
        }
    }

    private void BaseAction_OnAnyActionCompleted(
        object sender,
        BaseAction.OnAnyActionCompletedEventArgs e
    ) {
        Show();
    }

    private void TurnManager_OnTurnEnded(object sender, TurnManager.OnTurnEndedEventArgs e) {
        UpdateActionPointsVisibility(e.isPlayerTurn != unit.IsEnemy());
    }

    private void Unit_OnActionPointsChanged(object sender, Unit.OnActionPointsChangedEventArgs e) {
        UpdateActionPointsText(e.actionPoints);
    }

    private void UpdateActionPointsText(int actionPoints) {
        actionPointsText.SetText("{0}", actionPoints);
    }

    private void UpdateActionPointsVisibility(bool show) {
        actionPointsText.gameObject.SetActive(show);
    }

    private void Show() {
        healthBarUI.UpdateBarVisibility();
        UpdateActionPointsVisibility(unit.IsEnemy() != TurnManager.Instance.IsPlayerTurn());
    }

    private void Hide() {
        healthBarUI.Hide();
        UpdateActionPointsVisibility(false);
    }
}
