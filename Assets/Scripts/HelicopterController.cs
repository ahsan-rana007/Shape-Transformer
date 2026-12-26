using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class HelicopterController : MonoBehaviour
{
    public float upwardForce = 10.0f;
    public float raycastDistanceDown = 5.0f;
    public float raycastDistanceForward = 5.0f;
    float initialYPos;
    public LayerMask layerMask; // Assign the layer mask via Unity Editor
    [SerializeField] Vector3 offset;

    void Start()
    {
        initialYPos = transform.position.y;
    }

    void Update()
    {
        bool isHitDown = CheckForObstacles(Vector3.down, raycastDistanceDown);
        bool isHitForward = CheckForObstacles(Vector3.forward, raycastDistanceForward);

        if (isHitDown || isHitForward)
        {
            transform.Translate(Vector3.up * upwardForce * Time.deltaTime);
            initialYPos = transform.position.y;
        }
        else
        {
            Vector3 currentPosition = transform.position;
            currentPosition.y = initialYPos;
            transform.position = currentPosition;
        }
    }

    private bool CheckForObstacles(Vector3 direction, float length)
    {
        RaycastHit hit;
        // Use Raycast to check for obstacles in the given direction and distance
        return Physics.Raycast(transform.position + offset, direction, out hit, length, layerMask);
    }
}