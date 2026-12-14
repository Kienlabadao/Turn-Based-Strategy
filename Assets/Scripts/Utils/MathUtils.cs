using UnityEngine;

public static class MathUtils {
    public static Quaternion CalculateRotationOffset(
        Vector3 fromDirection,
        Vector3 toDirection
    ) {
        fromDirection.y = 0f;
        toDirection.y = 0f;

        return Quaternion.FromToRotation(fromDirection, toDirection);
    }

    public static Vector3 RotatePointAroundPivot(
        Vector3 point,
        Vector3 pivot,
        Quaternion rotation
    ) {
        return pivot + rotation * (point - pivot);
    }
}
