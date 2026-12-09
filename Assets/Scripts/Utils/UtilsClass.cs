using UnityEngine;
using UnityEngine.InputSystem;

public static class UtilsClass {
    public static Vector3 GetPointerWorldPosition() {
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());
        mouseWorldPosition.z = 0;

        return mouseWorldPosition;
    }
}
