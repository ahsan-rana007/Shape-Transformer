using UnityEngine;

public class CarController : MonoBehaviour
{
    [SerializeField] float length;
    [SerializeField] Transform rayTransform;
    [SerializeField] float poolSpeed = 50;
    [SerializeField] float normalSpeed = 340;
    [SerializeField] float snowSpeed = 50;

    PlayerController controller;
    Rigidbody rb;

    public LayerMask layerMask;

    private void OnEnable()
    {
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
        controller.canMove = true;
    }

    private void Update()
    {
        bool hitCombined = Physics.Raycast(rayTransform.position, rayTransform.forward, out RaycastHit Hit, length, layerMask);
        if (!controller.canMove && !hitCombined)
            return;
        if (hitCombined)
        {
            if (Hit.collider.tag.Contains("Wall"))
            {
                controller.canMove = false; 
                //rb.velocity = Vector3.zero;
                rb.drag = 0.1f;
            } 
            else if (Hit.collider.tag.Contains("wood"))
            {
                controller.canMove = false;
                rb.velocity = Vector3.zero;
            }
            else if (Hit.collider.tag.Contains("Slope"))
            {
                rb.drag += Time.deltaTime;
            }
            else
            {
                rb.drag = 1f;
                controller.canMove = true;
                bool pool = Hit.collider?.GetComponent<PoolField>() || Hit.collider?.GetComponent<PondField>();
                bool snow = Hit.collider?.GetComponent<SnowField>();

                if (pool)
                    controller.moveSpeed = poolSpeed;
                else if (snow)
                    controller.moveSpeed = snowSpeed;
                else
                    controller.moveSpeed = normalSpeed;
            }
        }
        else
        {
            controller.canMove = true;
            rb.drag = 1f;
            controller.moveSpeed = normalSpeed;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
/*        if (collision.collider.tag.Contains("Block"))
        {
            controller.canMove = false;
            rb.drag += Time.deltaTime;
        }
        if (collision.gameObject.tag.Contains("Wall"))
        {
            controller.canMove = false;
        }
        if (collision.gameObject.name.Contains("Wall"))
        {
            controller.canMove = false;
        }*/
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(rayTransform.position, rayTransform.forward * length);
    }
}
