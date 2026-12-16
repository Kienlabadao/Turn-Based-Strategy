using UnityEngine;
using UnityEngine.Animations.Rigging;

public class UnitRigWeaponLayer : RigConstraintLayer {
    [SerializeField] private Transform weaponConstraints;

    private MultiPositionConstraint weaponConstraintsMultiPositionConstraint;

    protected override void Awake() {
        base.Awake();

        weaponConstraintsMultiPositionConstraint =
            weaponConstraints.GetComponent<MultiPositionConstraint>();
    }

    public void SetOffset(Vector3 offset) {
        ModifyMultiPositionConstraintData(weaponConstraintsMultiPositionConstraint, data => {
            data.offset = offset;

            return data;
        });
    }
}
