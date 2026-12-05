using UnityEngine;

[RequireComponent(typeof(Animator))]
public class UnitAnimator : MonoBehaviour {
    private const string IS_WALKING = "IsWalking";

    [SerializeField] private Unit unit;

    private Animator animator;

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    private void Update() {
        animator.SetBool(IS_WALKING, unit.IsWalking());
    }
}
