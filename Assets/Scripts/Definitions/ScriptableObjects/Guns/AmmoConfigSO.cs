using UnityEngine;

[CreateAssetMenu(fileName = "AmmoConfigSO", menuName = "Scriptable Objects/Guns/AmmoConfigSO", order = 1)]
public class AmmoConfigSO : ScriptableObject {
    //public int maxAmmo;
    public int clipSize = 30;
    public float reloadDuration = 3f;
}
