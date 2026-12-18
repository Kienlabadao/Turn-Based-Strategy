using UnityEngine;

public class GunModel : MonoBehaviour {
    [SerializeField] private Transform magazineTransform;
    [SerializeField] private Transform shootPositionTransform;
    [SerializeField] private Transform leftHandGripTargetTransform;
    [SerializeField] private Transform rightHandGripTargetTransform;

    public Transform GetMagazineTransform() {
        return magazineTransform;
    }

    public Transform GetShootPositionTransform() {
        return shootPositionTransform;
    }

    public Transform GetLeftHandGripTargetTransform() {
        return leftHandGripTargetTransform;
    }

    public Transform GetRightHandGripTargetTransform() {
        return rightHandGripTargetTransform;
    }
}
