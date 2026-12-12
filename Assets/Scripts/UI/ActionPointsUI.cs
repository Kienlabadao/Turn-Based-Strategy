using TMPro;
using UnityEngine;

public class ActionPointsUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI actionPointsText;

    private void Awake() {
        Unit.OnAnyActionPointsChanged += Unit_OnAnyActionPointsChanged;
    }

    private void Start() {
        UnitActionManager.Instance.OnSelectedUnitChanged += UnitActionManager_OnSelectedUnitChanged;

        UpdateVisibility();
    }

    private void OnDestroy() {
        UnitActionManager.Instance.OnSelectedUnitChanged -= UnitActionManager_OnSelectedUnitChanged;
        Unit.OnAnyActionPointsChanged -= Unit_OnAnyActionPointsChanged;
    }

    private void UnitActionManager_OnSelectedUnitChanged(
        object sender,
        UnitActionManager.OnSelectedUnitChangedEventArgs e
    ) {
        UpdateVisibility(e.selectedUnit);
    }

    private void Unit_OnAnyActionPointsChanged(
        object sender,
        Unit.OnAnyActionPointsChangedEventArgs e
    ) {
        UpdateVisibility();
    }

    private void Show(Unit selectedUnit) {
        int actionPoints = selectedUnit.GetActionPoints();
        string actionPointsLabel = actionPoints == 1 ? "Action Point" : "Action Points";

        actionPointsText.text = $"{actionPointsLabel}: {actionPoints}";

        gameObject.SetActive(true);
    }

    private void UpdateVisibility(Unit selectedUnit) {
        if (selectedUnit != null) {
            Show(selectedUnit);
        } else {
            Hide();
        }
    }

    public void UpdateVisibility() {
        UpdateVisibility(
            UnitActionManager.Instance.GetSelectedUnit()
        );
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
