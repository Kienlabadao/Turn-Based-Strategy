using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UnitAnimator : MonoBehaviour {
    private const string IS_WALKING = "IsWalking";
    private const string SHOOT = "Shoot";
    private const string RELOAD = "Reload";

    [SerializeField] private Unit unit;

    private Animator animator;
    private MoveAction moveAction;
    private ShootAction shootAction;

    private void Awake() {
        animator = GetComponent<Animator>();

        if (unit.TryGetComponent<MoveAction>(out moveAction)) {
            moveAction.OnStartedMoving += MoveAction_OnStartedMoving;
            moveAction.OnStoppedMoving += MoveAction_OnStoppedMoving;
        }

        if (unit.TryGetComponent<ShootAction>(out shootAction)) {
            shootAction.OnShootingStarted += ShootAction_OnShootingStarted;
            shootAction.OnReloadingStarted += ShootAction_OnReloadingStarted;
        }
    }

    private void OnDestroy() {
        if (moveAction != null) {
            moveAction.OnStartedMoving -= MoveAction_OnStartedMoving;
            moveAction.OnStoppedMoving -= MoveAction_OnStoppedMoving;
        }

        if (shootAction != null) {
            shootAction.OnShootingStarted -= ShootAction_OnShootingStarted;
        }
    }

    private void MoveAction_OnStoppedMoving(object sender, System.EventArgs e) {
        animator.SetBool(IS_WALKING, false);
    }

    private void MoveAction_OnStartedMoving(object sender, System.EventArgs e) {
        animator.SetBool(IS_WALKING, true);
    }

    private void ShootAction_OnShootingStarted(object sender, System.EventArgs e) {
        animator.SetTrigger(SHOOT);
    }

    private void ShootAction_OnReloadingStarted(object sender, System.EventArgs e) {
        animator.SetTrigger(RELOAD);
    }
}
