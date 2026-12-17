using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

[AutoStaticsCleanup]
public partial class PointerHandler : MonoBehaviour {
    public static PointerHandler Instance { get; private set; }

    [SerializeField] private LayerMask floorLayerMask;
    [SerializeField] private LayerMask unitLayerMask;

    private bool canGetPosition;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError($"There is more than one PointerHandler instance! {transform} - {Instance}");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update() {
        HandlePosition();
    }

    private void HandlePosition() {
        RaycastHit raycastHit = GetRaycastHit(floorLayerMask);

        if (raycastHit.collider != null) {
            transform.position = raycastHit.point;
            canGetPosition = true;
        } else {
            transform.position = Vector3.zero;
            canGetPosition = false;
        }
    }

    private RaycastHit GetRaycastHit(LayerMask layerMask) {
        Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());

        Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, layerMask);

        return raycastHit;
    }

    public bool TryGetPositionOnFloor(out Vector3 position) {
        position = transform.position;

        return canGetPosition;
    }

    public bool TryGetUnit(out Unit unit) {
        RaycastHit raycastHit = GetRaycastHit(unitLayerMask);

        if (raycastHit.collider != null) {
            return raycastHit.collider.TryGetComponent<Unit>(out unit);
        } else {
            unit = null;

            return false;
        }
    }
}
