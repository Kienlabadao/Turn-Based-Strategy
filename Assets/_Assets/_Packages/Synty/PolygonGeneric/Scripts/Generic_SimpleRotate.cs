using UnityEngine;

public class Generic_SimpleRotate : MonoBehaviour {

    public bool rotX;
    public float rotXSpeed = 50f;
    public bool rotY;
    public float rotYSpeed = 50f;
    public bool rotZ;
    public float rotZSpeed = 50f;

    // Update is called once per frame
    void Update() {
        if (rotX == true) {
            transform.Rotate(rotXSpeed * Time.deltaTime * Vector3.left);
        }
        if (rotY == true) {
            transform.Rotate(rotYSpeed * Time.deltaTime * Vector3.up);
        }

        if (rotZ == true) {
            transform.Rotate(rotZSpeed * Time.deltaTime * Vector3.back);
        }

    }


}
