using UnityEngine;
public class DrillerController : MonoBehaviour
{
    [SerializeField] float rayLength;
    [SerializeField] Transform rayTransform;

    public LayerMask layerMask;

    Rigidbody rb;
    PlayerController controller;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<PlayerController>();
    }

    private void Update()
    {
        RaycastHit hit;
        bool raycastHit = Physics.Raycast(rayTransform.position, rayTransform.forward, out hit, rayLength, layerMask);

        if (raycastHit)
        {
            if (hit.collider.tag.Contains("Block"))
            {
                controller.canMove = false;
                rb.drag = 1000;
            }
            else
            {
                controller.canMove = true;
                rb.drag = 0f;
            }
        }
        else
        {
            controller.canMove = true;
            rb.drag = 0f;
        }
    
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.name.Contains("Wall"))
        {
            controller.canMove = false;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(rayTransform.position, rayTransform.forward * rayLength);
    }
}
