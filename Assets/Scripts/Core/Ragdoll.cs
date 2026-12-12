using UnityEngine;

public class Ragdoll : MonoBehaviour {
    private const float RAGDOLL_Y_OFFSET = 0.5f;

    [SerializeField] private Transform ragdollRootBone;

    private void MatchAllChildTransform(Transform root, Transform clone) {
        foreach (Transform child in root) {
            Transform cloneChild = clone.Find(child.name);

            if (cloneChild != null) {
                cloneChild.SetPositionAndRotation(child.position, child.rotation);

                MatchAllChildTransform(child, cloneChild);
            }
        }
    }

    private void ApplyForce(
        Vector3 forcePosition,
        Vector3 forceDirection,
        float forceStrength
    ) {
        Vector3 force = forceDirection.normalized * forceStrength;
        Rigidbody closestRigidbody = null;
        float closestDistance = float.MaxValue;

        foreach (Rigidbody rigidbody in ragdollRootBone.GetComponentsInChildren<Rigidbody>()) {
            float distance = Vector3.Distance(rigidbody.worldCenterOfMass, forcePosition);

            if (distance < closestDistance) {
                closestDistance = distance;
                closestRigidbody = rigidbody;
            }
        }

        if (closestRigidbody != null) {
            closestRigidbody.AddForce(
                force,
                ForceMode.Impulse
            );
        }
    }

    private void ApplyExplosionForce(
        Vector3 explosionPosition,
        float explosionStrength,
        float explosionRadius
    ) {
        foreach (Rigidbody rigidbody in ragdollRootBone.GetComponentsInChildren<Rigidbody>()) {
            rigidbody.AddExplosionForce(
                explosionStrength,
                explosionPosition,
                explosionRadius
            );
        }
    }

    public void Initialize(Transform originalRootBone) {
        MatchAllChildTransform(originalRootBone, ragdollRootBone);
    }

    public void InitializeWithForce(
        Transform originalRootBone,
        Vector3 forcePosition,
        Vector3 forceDirection,
        float forceStrength
    ) {
        Initialize(originalRootBone);

        transform.position += Vector3.up * RAGDOLL_Y_OFFSET;

        ApplyForce(forcePosition, forceDirection, forceStrength);
    }

    public void InitializeWithExplosionForce(
        Transform originalRootBone,
        Vector3 explosionPosition,
        float explosionStrength,
        float explosionRadius
    ) {
        Initialize(originalRootBone);

        ApplyExplosionForce(explosionPosition, explosionStrength, explosionRadius);
    }
}
