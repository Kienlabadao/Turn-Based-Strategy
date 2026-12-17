using UnityEngine;

public class Generic_SimpleTranslate : MonoBehaviour {
    public bool moveX;
    public float moveXSpeed = 2f;
    public bool moveY;
    public float moveYSpeed = 2f;
    public bool moveZ;
    public float moveZSpeed = 2f;

    void Update() {
        if (moveX == true) {
            transform.Translate(moveXSpeed * Time.deltaTime * Vector3.left);
        }
        if (moveY == true) {
            transform.Translate(moveYSpeed * Time.deltaTime * Vector3.up);
        }

        if (moveZ == true) {
            transform.Translate(moveZSpeed * Time.deltaTime * Vector3.back);
        }
    }
}

