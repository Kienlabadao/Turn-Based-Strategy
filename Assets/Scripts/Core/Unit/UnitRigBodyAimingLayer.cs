using UnityEngine;
using UnityEngine.Animations.Rigging;

public class UnitRigBodyAimingLayer : RigConstraintLayer {
    [SerializeField] private Transform spine1Constraints;
    [SerializeField] private Transform spine2onstraints;
    [SerializeField] private Transform headConstraints;

    private MultiAimConstraint spine1ConstraintsMultiAimConstraint;
    private MultiAimConstraint spine2ConstraintsMultiAimConstraint;
    private MultiAimConstraint headConstraintsMultiAimConstraint;

    protected override void Awake() {
        base.Awake();

        spine1ConstraintsMultiAimConstraint =
            spine1Constraints.GetComponent<MultiAimConstraint>();
        spine2ConstraintsMultiAimConstraint =
            spine2onstraints.GetComponent<MultiAimConstraint>();
        headConstraintsMultiAimConstraint =
            headConstraints.GetComponent<MultiAimConstraint>();
    }

    public void SetFollowTarget(Transform targetTransform, float weight = 1f) {
        ModifyMultiAimConstraintData(spine1ConstraintsMultiAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();
                sourceObjects.Add(new WeightedTransform(targetTransform, weight));

                return sourceObjects;
            });
        });

        ModifyMultiAimConstraintData(spine2ConstraintsMultiAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();
                sourceObjects.Add(new WeightedTransform(targetTransform, weight));

                return sourceObjects;
            });
        });

        ModifyMultiAimConstraintData(headConstraintsMultiAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();
                sourceObjects.Add(new WeightedTransform(targetTransform, weight));

                return sourceObjects;
            });
        });
    }

    public void ClearFollowTarget() {
        ModifyMultiAimConstraintData(spine1ConstraintsMultiAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();

                return sourceObjects;
            });
        });

        ModifyMultiAimConstraintData(spine2ConstraintsMultiAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();

                return sourceObjects;
            });
        });

        ModifyMultiAimConstraintData(headConstraintsMultiAimConstraint, data => {
            return ModifyMultiAimConstraintSourceObjects(data, (sourceObjects) => {
                sourceObjects.Clear();

                return sourceObjects;
            });
        });
    }
}
