using System;
using UnityEngine;

public class SpinAction : BaseAction {
    private const float FULL_ROTATION_DEGREES = 360f;

    private float totalSpinAmount;

    private void Update() {
        if (!isActive) {
            return;
        }

        float spinAmount = FULL_ROTATION_DEGREES * Time.deltaTime;

        transform.eulerAngles += new Vector3(0f, spinAmount, 0f);
        totalSpinAmount += spinAmount;

        if (totalSpinAmount >= FULL_ROTATION_DEGREES) {
            SetInactive();
        }
    }

    public void Spin(Action onActionComplete) {
        SetActive(onActionComplete);

        totalSpinAmount = 0f;
    }
}
