using UnityEngine;
using UnityEngine.Animations.Rigging;

public class UnitRigWeaponLayer : RigConstraintLayer {
    [SerializeField] private MultiPositionConstraint weaponHolderBaseConstraint;
    [SerializeField] private MultiAimConstraint weaponHolderAimConstraint;
    [SerializeField] private MultiParentConstraint weaponHolderParentConstraint;
    [SerializeField] private MultiParentConstraint rangedWeaponConstraint;

    protected override void Awake() {
        base.Awake();
    }

    public void SetAimFollowTarget(Transform targetTransform, float weight = 1f) {
        ModifyMultiAimConstraintData(weaponHolderAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();
                sourceObjects.Add(new WeightedTransform(targetTransform, weight));

                return sourceObjects;
            });
        });
    }

    public void ClearAimFollowTarget() {
        ModifyMultiAimConstraintData(weaponHolderAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();

                return sourceObjects;
            });
        });
    }
}
