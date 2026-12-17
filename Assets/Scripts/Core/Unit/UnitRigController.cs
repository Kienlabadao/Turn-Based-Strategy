using UnityEngine;
using UnityEngine.Animations.Rigging;

[RequireComponent(typeof(RigBuilder))]
[RequireComponent(typeof(Animator))]
public class UnitRigController : MonoBehaviour {
    [SerializeField] private Unit unit;
    [SerializeField] private UnitRigBodyAimingLayer unitRigBodyAimingLayer;
    [SerializeField] private UnitRigWeaponLayer unitRigWeaponLayer;
    [SerializeField] private UnitRigWeaponAimingLayer unitRigWeaponAimingLayer;
    [SerializeField] private UnitRigHandLayer unitRigHandLayer;
    [SerializeField] private float aimTransitionDuration = .2f;

    private RigBuilder rigBuilder;
    private Animator animator;
    private ShootAction shootAction;
    private float transitionTimer;
    private bool isTransitionToAimingRig = false;
    private bool isTransitionAwayFromAimingRig = false;

    private void Awake() {
        rigBuilder = GetComponent<RigBuilder>();
        animator = GetComponent<Animator>();

        if (unit.TryGetComponent<ShootAction>(out shootAction)) {
            shootAction.OnReloadingEnded += ShootAction_OnReloadingEnded;
            shootAction.OnAimingStarted += ShootAction_OnAimingStarted;
        }
    }

    private void Start() {
        unitRigBodyAimingLayer.SetFollowTarget(UnitAimPointHandler.Instance.transform);
        unitRigWeaponAimingLayer.SetFollowTarget(UnitAimPointHandler.Instance.transform);

        SetGun(unit.GetCurrentGun());
    }

    private void Update() {
        if (isTransitionToAimingRig) {
            transitionTimer -= Time.deltaTime;

            unitRigBodyAimingLayer.SetWeight(1 - (transitionTimer / aimTransitionDuration));
            unitRigWeaponAimingLayer.SetWeight(1 - (transitionTimer / aimTransitionDuration));

            if (transitionTimer <= 0f) {
                unitRigBodyAimingLayer.SetWeight(1f);
                unitRigWeaponAimingLayer.SetWeight(1f);

                isTransitionToAimingRig = false;
            }
        }

        if (isTransitionAwayFromAimingRig) {
            transitionTimer -= Time.deltaTime;

            unitRigBodyAimingLayer.SetWeight(transitionTimer / aimTransitionDuration);
            unitRigWeaponAimingLayer.SetWeight(transitionTimer / aimTransitionDuration);

            if (transitionTimer <= 0f) {
                unitRigBodyAimingLayer.SetWeight(0f);

                unitRigWeaponAimingLayer.SetWeight(0f);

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
        transitionTimer = aimTransitionDuration;
        isTransitionAwayFromAimingRig = true;
    }

    private void SetGun(Gun gun) {
        GunSO gunSO = gun.GetGunSO();

        unitRigWeaponLayer.SetOffset(gunSO.idlePositionOffset);
        unitRigWeaponAimingLayer.SetOffset(gunSO.aimingPositionOffset);

        unitRigHandLayer.SetTarget(
            gun.GetGunModel().GetLeftHandGripTargetTransform(),
            gun.GetGunModel().GetRightHandGripTargetTransform()
        );

        animator.Rebind();
        rigBuilder.Build();
    }
}
