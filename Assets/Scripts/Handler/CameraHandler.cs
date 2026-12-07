using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraHandler : MonoBehaviour {
    private const float ZOOM_STOPPING_DISTANCE = .1f;

    private enum ZoomDirection {
        Normal,
        Inverted
    }

    public event EventHandler<OnZoomAmountChangedEventArgs> OnZoomAmountChanged;
    public class OnZoomAmountChangedEventArgs : EventArgs {
        public float zoomAmount;
    }

    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] private float moveSpeed = 15f;
    [SerializeField] private float rotationSpeed = 100f;

    [SerializeField] private float defaultZoomAmount = 7f;
    [SerializeField] private ZoomDirection zoomDirection = ZoomDirection.Normal;
    [SerializeField] private float zoomStrength = 1f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minZoomAmount = 1f;
    [SerializeField] private float maxZoomAmount = 12f;

    private CinemachineFollow cinemachineFollow;
    private float currentZoomAmount;
    private float targetZoomAmount;

    private void Awake() {
        cinemachineFollow = cinemachineCamera.GetComponent<CinemachineFollow>();
    }

    private void Start() {
        cinemachineFollow.FollowOffset.y = defaultZoomAmount;
        currentZoomAmount = defaultZoomAmount;
        targetZoomAmount = defaultZoomAmount;
    }

    private void Update() {
        HandleMovement();
        HandleRotation();
        HandleZoom();
    }

    private void HandleMovement() {
        Vector3 inputVector = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) {
            inputVector.z = 1f;
        }
        if (Keyboard.current.sKey.isPressed) {
            inputVector.z = -1f;
        }
        if (Keyboard.current.aKey.isPressed) {
            inputVector.x = -1f;
        }
        if (Keyboard.current.dKey.isPressed) {
            inputVector.x = 1f;
        }

        inputVector = inputVector.normalized;

        // Account camera rotation into movement
        Vector3 moveDirection = transform.forward * inputVector.z + transform.right * inputVector.x;

        transform.position += moveSpeed * Time.deltaTime * moveDirection;
    }

    private void HandleRotation() {
        Vector3 inputVector = Vector3.zero;

        if (Keyboard.current.qKey.isPressed) {
            inputVector.y = 1f;
        }
        if (Keyboard.current.eKey.isPressed) {
            inputVector.y = -1f;
        }

        transform.eulerAngles += rotationSpeed * Time.deltaTime * inputVector;
    }

    private void HandleZoom() {
        float zoomDelta = zoomDirection switch {
            ZoomDirection.Normal => -Mouse.current.scroll.ReadValue().y,
            ZoomDirection.Inverted => Mouse.current.scroll.ReadValue().y,
            _ => throw new NotImplementedException($"ZoomDirection {zoomDirection} not implemented!"),
        };

        targetZoomAmount += zoomDelta * zoomStrength;
        targetZoomAmount = Mathf.Clamp(
            targetZoomAmount,
            minZoomAmount,
            maxZoomAmount
        );

        Zoom();
    }

    private void Zoom() {
        if (currentZoomAmount != targetZoomAmount) {
            currentZoomAmount = Mathf.Lerp(
                currentZoomAmount,
                targetZoomAmount,
                zoomSpeed * Time.deltaTime
            );

            cinemachineFollow.FollowOffset.y = currentZoomAmount;

            OnZoomAmountChanged?.Invoke(this, new OnZoomAmountChangedEventArgs {
                zoomAmount = currentZoomAmount
            });

            if (Mathf.Abs(targetZoomAmount - currentZoomAmount) <= ZOOM_STOPPING_DISTANCE) {
                currentZoomAmount = targetZoomAmount;
            }
        }
    }
}
