using UnityEngine;

public class GliderController : MonoBehaviour
{
    Rigidbody rb;
    

    public float rayLength = 1.4f;
    public float gravityScale = 2f;
    public float upwardForce = 1.4f;
    public float speed = 500;
    public PlayerController controller;

    public LayerMask flyPlane;
    [SerializeField] Transform rayTransform;    
    
    private void OnEnable()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<PlayerController>();
    }
    private void Update()
    {
        if (Physics.Raycast(rayTransform.position, rayTransform.forward, out RaycastHit hit, rayLength, ~flyPlane))
        {
            if (hit.collider)
            {
                rb.useGravity = true;
                var gliderPLane = hit.collider.gameObject.GetComponentInChildren<GliderFlyPlane>();
                if (gliderPLane)
                {
                    controller.moveSpeed = speed;
                }
                if(hit.collider.tag.Contains("Wall"))
                {
                    rb.velocity = Vector3.zero;//PlayerController.canMove = false;
                    controller.canMove = false;
                }
                else
                {
                    rb.velocity = Vector3.zero;//PlayerController.canMove = false;
                    controller.moveSpeed = 50;
                }
            }
        }
        else
        {
            rb.useGravity = false;
            rb.AddForce(Vector3.down * gravityScale, ForceMode.Acceleration);
            controller.moveSpeed = speed;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(rayTransform.position, rayTransform.forward * rayLength);
    }

    public void AddUpwardForce()
    {
        rb.AddForce(Vector3.up * upwardForce, ForceMode.Impulse);
    }
    //private void OnCollisionEnter(Collision collision)
    //{


    //}
    //private void OnCollisionExit(Collision collision)
    //{
    //    var gliderPLane = collision.gameObject.GetComponentInChildren<GliderFlyPlane>();
    //    if (gliderPLane)
    //    {
    //        controller.moveSpeed = speed;
    //    }
    //    else
    //    {
    //        rb.velocity = Vector3.zero;
    //        PlayerController.canMove = false;
    //        controller.moveSpeed = 50;
    //    }
    //}
}
