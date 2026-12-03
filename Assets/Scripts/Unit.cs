using UnityEngine;
using UnityEngine.InputSystem;

public class Unit : MonoBehaviour {
    private const float STOPPING_DISTANCE = .1f;

    [SerializeField] private float moveSpeed = 4f;

    private Vector3 targetPosition;
    private bool istargetPositionReached = true;

    private void Update() {
        if (!istargetPositionReached) {
            Vector3 moveDirection = (targetPosition - transform.position).normalized;

            transform.position += moveSpeed * Time.deltaTime * moveDirection;

            if (Vector3.Distance(targetPosition, transform.position) <= STOPPING_DISTANCE) {
                istargetPositionReached = true;

                transform.position = targetPosition;
            }
        }

        if (Mouse.current.leftButton.wasPressedThisFrame) {
            if (PointerHandler.Instance.TryGetPosition(out Vector3 position)) {
                SetTargetPosition(position);
            }
        }
    }

    private void SetTargetPosition(Vector3 targetPosition) {
        this.targetPosition = targetPosition;

        istargetPositionReached = false;
    }
}
