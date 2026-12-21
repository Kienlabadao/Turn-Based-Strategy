using UnityEngine;

public class UnitRigReloadingStateBehavior : StateMachineBehaviour {
    public override void OnStateMachineExit(Animator animator, int stateMachinePathHash) {
        animator.GetComponent<UnitAnimator>().OnReloadingAnimationCompleted();
    }
}
