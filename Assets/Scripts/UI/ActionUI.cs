using UnityEngine;

public class ActionUI : MonoBehaviour {
    [SerializeField] private ActionSelectUI actionSelectUI;
    [SerializeField] private ActionPointsUI actionPointsUI;

    private void Start() {
        UnitActionManager.Instance.OnBusyChanged += UnitActionManager_OnBusyChanged;
    }

    private void OnDestroy() {
        UnitActionManager.Instance.OnBusyChanged -= UnitActionManager_OnBusyChanged;
    }

    private void UnitActionManager_OnBusyChanged(
        object sender,
        UnitActionManager.OnBusyChangedEventArgs e
    ) {
        if (e.isBusy) {
            actionSelectUI.Hide();
            actionPointsUI.Hide();
        } else {
            actionSelectUI.UpdateVisibility();
            actionPointsUI.UpdateVisibility();
        }
    }
}
