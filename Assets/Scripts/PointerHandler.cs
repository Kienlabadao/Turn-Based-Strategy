using UnityEngine;
using UnityEngine.InputSystem;

public class PointerHandler : MonoBehaviour {
    public static PointerHandler Instance { get; private set; }

    [SerializeField] private LayerMask floorLayoutMask;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one PointerHandler instance!");
        }
        Instance = this;
    }

    private void Update() {
        if (TryGetPosition(out Vector3 position)) {
            transform.position = position;
        }
    }

    private RaycastHit GetRaycastHit() {
        Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());

        Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, Instance.floorLayoutMask);

        return raycastHit;
    }

    public bool TryGetPosition(out Vector3 position) {
        RaycastHit raycastHit = GetRaycastHit();

        if (raycastHit.collider != null) {
            position = raycastHit.point;

            return true;
        } else {
            position = Vector3.zero;

            return false;
        }
    }

    public Vector3 GetPosition() {
        return GetRaycastHit().point;
    }
}
