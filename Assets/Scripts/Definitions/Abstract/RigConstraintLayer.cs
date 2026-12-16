using System;
using UnityEngine;
using UnityEngine.Animations.Rigging;

[RequireComponent(typeof(Rig))]
public abstract class RigConstraintLayer : MonoBehaviour {
    [SerializeField] private RigBuilder rigBuilder;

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

        RebuildRig();
    }

    protected MultiAimConstraintData ModifyMultiAimConstraintSourceObjects(
        MultiAimConstraintData data,
        Func<WeightedTransformArray, WeightedTransformArray> modifySourceObjects
    ) {
        data.sourceObjects = modifySourceObjects(data.sourceObjects);

        return data;
    }

    protected void RebuildRig() {
        rigBuilder.Build();
    }

    public void SetWeight(float weight) {
        rig.weight = weight;
    }
}
