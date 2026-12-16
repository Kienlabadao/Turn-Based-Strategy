using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UnitAnimator : MonoBehaviour {
    private const string IS_WALKING = "IsWalking";
    private const string AIM = "Aim";
    private const string SHOOT = "Shoot";
    private const string RELOAD = "Reload";
    private const string SHOOT_SPEED_MULTIPLIER = "ShootSpeedMultiplier";
    private const string RELOADING_SPEED_MULTIPLIER = "ReloadingSpeedMultiplier";

    [SerializeField] private Unit unit;
    [SerializeField] private AnimationClip shootAnimationClip;
    [SerializeField] private AnimationClip reloadingAnimationClip;

    private Animator animator;
    private MoveAction moveAction;
    private ShootAction shootAction;
    private float shootAnimationClipLength;
    private float reloadingAnimationClipLength;

    private void Awake() {
        animator = GetComponent<Animator>();

        if (unit.TryGetComponent<MoveAction>(out moveAction)) {
            moveAction.OnStartedMoving += MoveAction_OnStartedMoving;
            moveAction.OnStoppedMoving += MoveAction_OnStoppedMoving;
        }

        if (unit.TryGetComponent<ShootAction>(out shootAction)) {
            shootAction.OnShootingStarted += ShootAction_OnShootingStarted;
            shootAction.OnReloadingStarted += ShootAction_OnReloadingStarted;
            shootAction.OnAimingStarted += ShootAction_OnAimingStarted;

            shootAnimationClipLength = shootAnimationClip.length;
            reloadingAnimationClipLength = reloadingAnimationClip.length;
        }
    }

    private void OnDestroy() {
        if (moveAction != null) {
            moveAction.OnStartedMoving -= MoveAction_OnStartedMoving;
            moveAction.OnStoppedMoving -= MoveAction_OnStoppedMoving;
            shootAction.OnAimingStarted -= ShootAction_OnAimingStarted;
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

    private void ShootAction_OnAimingStarted(object sender, System.EventArgs e) {
        animator.SetTrigger(AIM);
    }

    private void ShootAction_OnShootingStarted(
        object sender,
        ShootAction.OnShootingStartedEventArgs e
    ) {
        float speed = shootAnimationClipLength / e.recoilDuration;

        animator.SetFloat(SHOOT_SPEED_MULTIPLIER, speed);
        animator.SetTrigger(SHOOT);
    }

    private void ShootAction_OnReloadingStarted(
        object sender,
        ShootAction.OnReloadingStartedEventArgs e
    ) {
        float speed = reloadingAnimationClipLength / e.reloadingDuration;

        animator.SetFloat(RELOADING_SPEED_MULTIPLIER, speed);
        animator.SetTrigger(RELOAD);
    }
}
