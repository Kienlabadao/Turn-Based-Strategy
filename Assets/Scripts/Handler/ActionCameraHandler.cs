using System;
using Unity.Cinemachine;
using UnityEngine;

public class ActionCameraHandler : MonoBehaviour {
    private enum CameraPerspective {
        FirstPerson,
        ThirdPerson
    }

    [SerializeField] private CinemachineCamera actionCinemachineCamera;
    [SerializeField]
    private CameraPerspective cameraPerspective
        = CameraPerspective.FirstPerson;

    private void Awake() {
        BaseAction.OnAnyActionStarted += BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted += BaseAction_OnAnyActionCompleted;
    }

    private void Start() {
        actionCinemachineCamera.gameObject.SetActive(false);
    }

    private void OnDestroy() {
        BaseAction.OnAnyActionStarted -= BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted -= BaseAction_OnAnyActionCompleted;
    }

    private void BaseAction_OnAnyActionCompleted(object sender, System.EventArgs e) {
        HideActionCinemachineCamera();
    }

    private void BaseAction_OnAnyActionStarted(
        object sender,
        BaseAction.OnAnyActionStartedEventArgs e
    ) {
        Transform followTransform = cameraPerspective switch {
            CameraPerspective.FirstPerson => e.unit.GetFirstPersonShootingCameraViewPositionTransform(),
            CameraPerspective.ThirdPerson => e.unit.GetThirdPersonShootingCameraViewPositionTransform(),
            _ => throw new NotImplementedException(
                $"CameraPerspective {cameraPerspective} not implemented!"
            ),
        };

        switch (sender) {
            case ShootAction _:
                ShowActionCinemachineCamera(followTransform);

                break;
            case ReloadAction _:
                ShowActionCinemachineCamera(followTransform);

                break;
        }
    }

    private void ShowActionCinemachineCamera(Transform followTransform) {
        actionCinemachineCamera.Follow = followTransform;

        actionCinemachineCamera.gameObject.SetActive(true);
    }

    private void HideActionCinemachineCamera() {
        actionCinemachineCamera.gameObject.SetActive(false);
    }
}
