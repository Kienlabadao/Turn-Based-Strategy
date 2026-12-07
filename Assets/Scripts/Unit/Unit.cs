using UnityEngine;

public class Unit : MonoBehaviour {
    private const float STOPPING_DISTANCE = .1f;

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotateSpeed = 360f;

    private Vector3 targetPosition;
    private GridPosition gridPosition;
    private bool isTargetPositionReached = true;

    private void Start() {
        gridPosition = GridManager.Instance.GetGridPosition(transform.position);

        GridManager.Instance.SetUnitAtGridPosition(gridPosition, this);
    }

    private void Update() {
        HandleMovement();
    }

    private void HandleMovement() {
        if (!isTargetPositionReached) {
            Vector3 moveDirection = (targetPosition - transform.position).normalized;

            transform.position += moveSpeed * Time.deltaTime * moveDirection;

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotateSpeed * Time.deltaTime
            );

            GridPosition newGridPosition = GridManager.Instance.GetGridPosition(transform.position);
            if (newGridPosition != gridPosition) {
                GridManager.Instance.MoveUnitGridPosition(this, gridPosition, newGridPosition);

                gridPosition = newGridPosition;
            }

            if (Vector3.Distance(targetPosition, transform.position) <= STOPPING_DISTANCE) {
                isTargetPositionReached = true;

                transform.position = targetPosition;
            }
        }
    }

    public void SetTargetPosition(Vector3 targetPosition) {
        this.targetPosition = targetPosition;

        isTargetPositionReached = false;
    }

    public bool IsWalking() {
        return !isTargetPositionReached;
    }
}
