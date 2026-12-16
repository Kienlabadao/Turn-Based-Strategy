using UnityEngine;

public class UnitRigController : MonoBehaviour {
    [SerializeField] private Unit unit;
    [SerializeField] private UnitRigWeaponAimingLayer unitRigWeaponAiming;
    [SerializeField] private UnitRigBodyAimingLayer unitRigBodyAimingLayer;
    [SerializeField] private float aimTransitionDuration = .2f;

    private ShootAction shootAction;
    private float transitionTimer;
    private bool isTransitionToAimingRig = false;
    private bool isTransitionAwayFromAimingRig = false;

    private void Awake() {
        if (unit.TryGetComponent<ShootAction>(out shootAction)) {
            shootAction.OnReloadingEnded += ShootAction_OnReloadingEnded;
            shootAction.OnAimingStarted += ShootAction_OnAimingStarted;
        }
    }

    private void Start() {
        unitRigBodyAimingLayer.SetFollowTarget(UnitAimPointHandler.Instance.transform);
        unitRigWeaponAiming.SetFollowTarget(UnitAimPointHandler.Instance.transform);
    }

    private void Update() {
        if (isTransitionToAimingRig) {
            transitionTimer -= Time.deltaTime;

            unitRigBodyAimingLayer.SetWeight(1 - (transitionTimer / aimTransitionDuration));
            unitRigWeaponAiming.SetWeight(1 - (transitionTimer / aimTransitionDuration));

            if (transitionTimer <= 0f) {
                unitRigBodyAimingLayer.SetWeight(1f);
                unitRigWeaponAiming.SetWeight(1f);

                isTransitionToAimingRig = false;
            }
        }

        if (isTransitionAwayFromAimingRig) {
            transitionTimer -= Time.deltaTime;

            unitRigBodyAimingLayer.SetWeight(transitionTimer / aimTransitionDuration);
            unitRigWeaponAiming.SetWeight(transitionTimer / aimTransitionDuration);

            if (transitionTimer <= 0f) {
                unitRigBodyAimingLayer.SetWeight(0f);

                unitRigWeaponAiming.SetWeight(0f);

                isTransitionAwayFromAimingRig = false;
            }
        }
    }

    private void OnDestroy() {
        if (shootAction != null) {
            shootAction.OnReloadingEnded += ShootAction_OnReloadingEnded;
            shootAction.OnAimingStarted += ShootAction_OnAimingStarted;
        }
    }

    private void ShootAction_OnAimingStarted(
        object sender,
        ShootAction.OnAimingStartedEventArgs e
    ) {
        transitionTimer = aimTransitionDuration;
        isTransitionToAimingRig = true;
    }

    private void ShootAction_OnReloadingEnded(object sender, System.EventArgs e) {
        isTransitionAwayFromAimingRig = true;
    }
}
