using System.Collections.Generic;
using UnityEngine;

public class ActionSelectUI : MonoBehaviour {
    [SerializeField] private ActionSelectSingleUI actionSelectTemplate;

    private readonly List<ActionSelectSingleUI> actionSelectSingleUIList = new List<ActionSelectSingleUI>();

    private void Start() {
        UnitActionManager.Instance.OnSelectedUnitChanged += UnitActionManager_OnSelectedUnitChanged;
        UnitActionManager.Instance.OnSelectedActionChanged += UnitActionManager_OnSelectedActionChanged;

        actionSelectTemplate.gameObject.SetActive(false);

        UpdateVisibility();
    }

    private void OnDestroy() {
        UnitActionManager.Instance.OnSelectedUnitChanged -= UnitActionManager_OnSelectedUnitChanged;
        UnitActionManager.Instance.OnSelectedActionChanged -= UnitActionManager_OnSelectedActionChanged;
    }

    private void UnitActionManager_OnSelectedUnitChanged(
        object sender,
        UnitActionManager.OnSelectedUnitChangedEventArgs e
    ) {
        UpdateVisibility(e.selectedUnit, e.selectedActionSO);
    }

    private void UnitActionManager_OnSelectedActionChanged(
        object sender,
        UnitActionManager.OnSelectedActionChangedEventArgs e
    ) {
        foreach (ActionSelectSingleUI actionSelectSingleUI in actionSelectSingleUIList) {
            actionSelectSingleUI.UpdateSelectedVisual(e.selectedActionSO);
        }
    }

    private void Show(Unit selectedUnit, ActionSO selectedActionSO) {
        ClearAllChilds();

        actionSelectSingleUIList.Clear();

        foreach (ActionSO actionSO in selectedUnit.GetActionSOArray()) {
            ActionSelectSingleUI actionSelectSingleUI = Instantiate(actionSelectTemplate, transform);

            actionSelectSingleUI.gameObject.SetActive(true);

            actionSelectSingleUI.SetActionSO(actionSO);
            actionSelectSingleUI.UpdateSelectedVisual(selectedActionSO);

            actionSelectSingleUIList.Add(actionSelectSingleUI);
        }

        gameObject.SetActive(true);
    }

    private void ClearAllChilds() {
        foreach (Transform child in transform) {
            if (child != actionSelectTemplate.transform) {
                Destroy(child.gameObject);
            }
        }
    }

    private void UpdateVisibility(Unit selectedUnit, ActionSO selectedActionSO) {
        if (selectedUnit != null) {
            Show(selectedUnit, selectedActionSO);
        } else {
            Hide();
        }
    }

    public void UpdateVisibility() {
        UpdateVisibility(
            UnitActionManager.Instance.GetSelectedUnit(),
            UnitActionManager.Instance.GetSelectedActionSO()
        );
    }

    public void Hide() {
        ClearAllChilds();

        actionSelectSingleUIList.Clear();

        gameObject.SetActive(false);
    }
}
