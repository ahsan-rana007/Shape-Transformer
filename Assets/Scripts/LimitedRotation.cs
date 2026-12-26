using UnityEngine;
public class LimitedRotation : MonoBehaviour
{
    public float maxRotationAngle = 45f;

    void Update()
    {
        // Assuming your vehicle rotation is controlled by the transform.rotation
        float currentRotationX = transform.rotation.eulerAngles.x;

        // Clamping the rotation on the X axis
        float clampedRotationX = Mathf.Clamp(currentRotationX, -maxRotationAngle, maxRotationAngle);

        // Applying the clamped rotation
        transform.rotation = Quaternion.Euler(clampedRotationX, 0f, 0f);
    }
}