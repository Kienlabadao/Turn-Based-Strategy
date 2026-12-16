using UnityEngine;
using UnityEngine.Animations.Rigging;

public class UnitRigHandLayer : RigConstraintLayer {
    [SerializeField] private Transform leftArmConstraints;
    [SerializeField] private Transform rightArmConstraints;

    private TwoBoneIKConstraint leftArmConstraintsTwoBoneIKConstraint;
    private TwoBoneIKConstraint rightArmConstraintsTwoBoneIKConstraint;

    protected override void Awake() {
        base.Awake();

        leftArmConstraintsTwoBoneIKConstraint =
            leftArmConstraints.GetComponent<TwoBoneIKConstraint>();
        rightArmConstraintsTwoBoneIKConstraint =
            rightArmConstraints.GetComponent<TwoBoneIKConstraint>();
    }

    public void SetTarget(
        Transform leftArmTargetTransform,
        Transform rightArmTargetTransform
    ) {
        ModifyTwoBoneIKConstraintData(leftArmConstraintsTwoBoneIKConstraint, (data) => {
            data.target = leftArmTargetTransform;

            return data;
        });

        ModifyTwoBoneIKConstraintData(rightArmConstraintsTwoBoneIKConstraint, (data) => {
            data.target = rightArmTargetTransform;

            return data;
        });
    }
}
