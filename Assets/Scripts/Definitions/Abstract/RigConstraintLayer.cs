using System;
using UnityEngine;
using UnityEngine.Animations.Rigging;

[RequireComponent(typeof(Rig))]
public abstract class RigConstraintLayer : MonoBehaviour {
    protected Rig rig;

    protected virtual void Awake() {
        rig = GetComponent<Rig>();
    }

    protected void ModifyMultiAimConstraintData(
        MultiAimConstraint multiAimConstraint,
        Func<MultiAimConstraintData, MultiAimConstraintData> modifyData
    ) {
        MultiAimConstraintData data = multiAimConstraint.data;

        data = modifyData(data);

        multiAimConstraint.data = data;
    }

    protected MultiAimConstraintData ModifyMultiAimConstraintSourceObjects(
        MultiAimConstraintData data,
        Func<WeightedTransformArray, WeightedTransformArray> modifySourceObjects
    ) {
        data.sourceObjects = modifySourceObjects(data.sourceObjects);

        return data;
    }

    protected void ModifyMultiPositionConstraintData(
        MultiPositionConstraint multiPositionConstraint,
        Func<MultiPositionConstraintData, MultiPositionConstraintData> modifyData
    ) {
        MultiPositionConstraintData data = multiPositionConstraint.data;

        data = modifyData(data);

        multiPositionConstraint.data = data;
    }

    protected void ModifyTwoBoneIKConstraintData(
        TwoBoneIKConstraint twoBoneIKConstraint,
        Func<TwoBoneIKConstraintData, TwoBoneIKConstraintData> modifyData
    ) {
        TwoBoneIKConstraintData data = twoBoneIKConstraint.data;

        data = modifyData(data);

        twoBoneIKConstraint.data = data;
    }

    public void SetWeight(float weight) {
        rig.weight = weight;
    }
}
