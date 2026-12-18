using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UnitAnimator : MonoBehaviour {
    private const string IS_WALKING = "IsWalking";
    private const string SHOOT_SPEED_MULTIPLIER = "ShootSpeedMultiplier";
    private const string IS_AIMING = "IsAiming";
    private const string IS_SHOOTING = "IsShooting";
    private const string IS_RELOADING = "IsReloading";

    [SerializeField] private Unit unit;
    [SerializeField] private UnitRigAnimator unitRigAnimator;
    [SerializeField] private AnimationClip shootAnimationClip;
    [SerializeField] private AnimationClip reloadingAnimationClip;

    private Animator animator;
    private MoveAction moveAction;
    private ShootAction shootAction;
    private ReloadAction reloadAction;
    private float shootAnimationClipLength;
    private float reloadingAnimationClipLength;

    private void Awake() {
        animator = GetComponent<Animator>();

        if (unit.TryGetComponent<MoveAction>(out moveAction)) {
            moveAction.OnStartedMoving += MoveAction_OnStartedMoving;
            moveAction.OnStoppedMoving += MoveAction_OnStoppedMoving;
        }

        if (unit.TryGetComponent<ShootAction>(out shootAction)) {
            shootAction.OnAimingStarted += ShootAction_OnAimingStarted;
            shootAction.OnShootingStarted += ShootAction_OnShootingStarted;
            shootAction.OnShootingEnded += ShootAction_OnShootingEnded;

            shootAnimationClipLength = shootAnimationClip.length;
        }

        if (unit.TryGetComponent<ReloadAction>(out reloadAction)) {
            reloadAction.OnReloadingStarted += ReloadAction_OnReloadingStarted;

            reloadingAnimationClipLength = reloadingAnimationClip.length;
        }
    }

    private void OnDestroy() {
        if (moveAction != null) {
            moveAction.OnStartedMoving -= MoveAction_OnStartedMoving;
            moveAction.OnStoppedMoving -= MoveAction_OnStoppedMoving;
        }

        if (shootAction != null) {
            shootAction.OnAimingStarted -= ShootAction_OnAimingStarted;
            shootAction.OnShootingStarted -= ShootAction_OnShootingStarted;
            shootAction.OnShootingEnded -= ShootAction_OnShootingEnded;
        }

        if (reloadAction != null) {
            reloadAction.OnReloadingStarted -= ReloadAction_OnReloadingStarted;
        }
    }

    private void MoveAction_OnStoppedMoving(object sender, System.EventArgs e) {
        animator.SetBool(IS_WALKING, false);
    }

    private void MoveAction_OnStartedMoving(object sender, System.EventArgs e) {
        animator.SetBool(IS_WALKING, true);
    }

    private void ShootAction_OnAimingStarted(object sender, System.EventArgs e) {
        animator.SetBool(IS_SHOOTING, true);

        unitRigAnimator.HandleOnAimingStarted();
    }

    private void ShootAction_OnShootingStarted(
        object sender,
        ShootAction.OnShootingStartedEventArgs e
    ) {
        float speed = shootAnimationClipLength / e.recoilDuration;

        animator.SetFloat(SHOOT_SPEED_MULTIPLIER, speed);
    }

    private void ShootAction_OnShootingEnded(object sender, EventArgs e) {
        animator.SetBool(IS_SHOOTING, false);

        unitRigAnimator.HandleOnShootingEnded();
    }

    private void ReloadAction_OnReloadingStarted(
        object sender,
        ReloadAction.OnReloadingStartedEventArgs e
    ) {
        animator.SetBool(IS_RELOADING, true);

        unitRigAnimator.HandleOnReloadingStarted(
            reloadingAnimationClipLength / e.reloadingDuration,
            e.onSlidePulledAction,
            () => {
                animator.SetBool(IS_RELOADING, false);

                e.onReloadingAnimationCompletedAction?.Invoke();
            });
    }
}
