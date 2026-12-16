using UnityEngine;
using UnityEngine.Animations.Rigging;
public class UnitRigWeaponAimingLayer : RigConstraintLayer {
    [SerializeField] private Transform weaponConstraints;

    private MultiAimConstraint weaponConstraintsMultiAimConstraint;
    private MultiPositionConstraint weaponConstraintsMultiPositionConstraint;

    protected override void Awake() {
        base.Awake();

        weaponConstraintsMultiAimConstraint =
            weaponConstraints.GetComponent<MultiAimConstraint>();
        weaponConstraintsMultiPositionConstraint =
            weaponConstraints.GetComponent<MultiPositionConstraint>();
    }

    public void SetOffset(Vector3 offset) {
        ModifyMultiPositionConstraintData(weaponConstraintsMultiPositionConstraint, data => {
            data.offset = offset;

            return data;
        });
    }

    public void SetFollowTarget(Transform targetTransform, float weight = 1f) {
        ModifyMultiAimConstraintData(weaponConstraintsMultiAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();
                sourceObjects.Add(new WeightedTransform(targetTransform, weight));

                return sourceObjects;
            });
        });
    }

    public void ClearFollowTarget() {
        ModifyMultiAimConstraintData(weaponConstraintsMultiAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();

                return sourceObjects;
            });
        });
    }
}
