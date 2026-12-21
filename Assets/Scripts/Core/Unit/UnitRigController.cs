using UnityEngine;
using UnityEngine.Animations.Rigging;

[RequireComponent(typeof(RigBuilder))]
[RequireComponent(typeof(Animator))]
public class UnitRigController : MonoBehaviour {
    [SerializeField] private Unit unit;
    [SerializeField] private UnitRigBodyAimingLayer unitRigBodyAimingLayer;
    [SerializeField] private UnitRigWeaponLayer unitRigWeaponLayer;
    [SerializeField] private UnitRigHandLayer unitRigHandLayer;

    private RigBuilder rigBuilder;

    private void Awake() {
        rigBuilder = GetComponent<RigBuilder>();
    }

    private void Start() {
        unitRigBodyAimingLayer.SetFollowTarget(UnitAimPointHandler.Instance.transform);
        unitRigWeaponLayer.SetAimFollowTarget(UnitAimPointHandler.Instance.transform);

        rigBuilder.Build();
    }
}
