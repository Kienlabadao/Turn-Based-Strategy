using UnityEngine;
using UnityEngine.Animations.Rigging;
public class UnitRigWeaponAimingLayer : RigConstraintLayer {
    [SerializeField] private Transform weaponConstraints;

    private MultiAimConstraint weaponConstraintsMultiAimConstraint;

    protected override void Awake() {
        base.Awake();

        weaponConstraintsMultiAimConstraint =
            weaponConstraints.GetComponent<MultiAimConstraint>();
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
