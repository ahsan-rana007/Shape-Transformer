using UnityEngine;

public class GliderFlyPlane : MonoBehaviour
{
    private void OnCollisionExit(Collision collision)
    {
        var glider = collision.gameObject.GetComponent<GliderController>();
        if(glider)
        {
            glider.AddUpwardForce();
        }
    }
}
