using Unity.Cinemachine;
using UnityEngine;

public class ActionCameraHandler : MonoBehaviour {
    [SerializeField] private CinemachineCamera actionCinemachineCamera;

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
        switch (sender) {
            case ShootAction _:
                ShowActionCinemachineCamera(e.unit.GetFirstPersonShootingCameraViewPositionTransform());

                break;
            case ReloadAction _:
                ShowActionCinemachineCamera(e.unit.GetFirstPersonShootingCameraViewPositionTransform());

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
