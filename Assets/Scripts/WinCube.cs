using UnityEngine;

public class WinCube : MonoBehaviour
{
    public GameObject[] winParticleEffect;
    public  Vector3 GetFinishingPointPOS()
    {
        return gameObject.transform.position;
    }
}
