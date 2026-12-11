using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class UnitSelectedVisual : MonoBehaviour {
    [SerializeField] private Unit unit;

    private MeshRenderer meshRenderer;

    private void Awake() {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Start() {
        UnitActionManager.Instance.OnSelectedUnitChanged += UnitActionManager_OnSelectedUnitChanged;

        UpdateVisual();
    }

    private void OnDestroy() {
        UnitActionManager.Instance.OnSelectedUnitChanged -= UnitActionManager_OnSelectedUnitChanged;
    }

    private void UnitActionManager_OnSelectedUnitChanged(
        object sender,
        UnitActionManager.OnSelectedUnitChangedEventArgs e
    ) {
        UpdateVisual();
    }

    private void UpdateVisual() {
        if (UnitActionManager.Instance.GetSelectedUnit() == unit) {
            Show();
        } else {
            Hide();
        }
    }

    private void Show() {
        meshRenderer.enabled = true;
    }

    private void Hide() {
        meshRenderer.enabled = false;
    }
}
