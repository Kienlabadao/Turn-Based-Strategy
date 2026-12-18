using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UnitRigAnimator : MonoBehaviour {
    private const string IS_AIMING = "IsAiming";
    private const string RELOAD = "Reload";
    private const string RELOADING_SPEED_MULTIPLIER = "ReloadingSpeedMultiplier";

    private Animator animator;
    private Action onSlidePulledAction;
    private Action onReloadingAnimationCompletedAction;

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    private void UnitRigAnimationEvent_OnSlidePulled(object sender, System.EventArgs e) {
        onSlidePulledAction();
    }

    public void HandleOnAimingStarted() {
        animator.SetBool(IS_AIMING, true);
    }

    public void HandleOnShootingEnded() {
        animator.SetBool(IS_AIMING, false);
    }

    public void HandleOnReloadingStarted(
        float clipSpeedMultiplier,
        Action onSlidePulledAction,
        Action onReloadingAnimationCompletedAction
    ) {
        this.onSlidePulledAction = onSlidePulledAction;
        this.onReloadingAnimationCompletedAction = onReloadingAnimationCompletedAction;

        animator.SetFloat(RELOADING_SPEED_MULTIPLIER, clipSpeedMultiplier);
        animator.SetTrigger(RELOAD);
    }

    public void OnReloadingAnimationCompleted() {
        onReloadingAnimationCompletedAction?.Invoke();
    }
}
