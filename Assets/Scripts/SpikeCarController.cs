using UnityEngine;
public class SpikeCarController : MonoBehaviour
{
    public Vector3 offset;
    public float length = 1.4f;
    PlayerController controller;
    bool isOnSlope;
    private void OnEnable()
    {
        controller = GetComponent<PlayerController>();
    }
    private void Update()
    {
        bool hitForward = Physics.Raycast(transform.position + offset, transform.forward, out RaycastHit hit, length);
        bool hitDown = Physics.Raycast(transform.position + offset, Vector3.down, out RaycastHit downHit, length);

        if (hitForward)
        {
            bool isStairs = hit.collider.CompareTag("Stairs"); // Check if the collider's tag is "Stairs"
            if (isStairs)
            {
                controller.canMove = false;
            }
            else
            {
                controller.canMove = true;
            }
        }
        else if (hitDown && !isOnSlope)
        {
            var pool = downHit.collider.GetComponent<PoolField>();
            if (pool)
            {
                controller.moveSpeed = 160;
            }
            else
            {
                controller.moveSpeed = 350;
            }
        }
        else
        {
            controller.canMove = true;
            controller.moveSpeed = 350;
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        // Check if the car is on a slope (assuming SloppyRoad is a script on slope objects)
        if (collision.gameObject.GetComponent<SloppyRoad>())
        {
            isOnSlope = true;
        }
        else
        {
            isOnSlope = false;
        }
    }
    private void OnDrawGizmos()
    {
        //Physics.Raycast(transform.position, Vector3.forward, out RaycastHit hit, 2f);
        Debug.DrawRay(transform.position + offset, Vector3.forward, color: Color.blue, length);
        Debug.DrawRay(transform.position + offset, Vector3.down, color: Color.blue, length);
    }
}
