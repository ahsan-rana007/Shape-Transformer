using UnityEngine;

public class SnowmobileController : MonoBehaviour
{
    [SerializeField] LayerMask layerMask;
    PlayerController controller;
    [SerializeField] float snowSpeed = 320;
    [SerializeField] float poolSpeed = 50;
    [SerializeField] float normalSpeed = 50;
    [SerializeField] float roadSpeed = 50;
    [SerializeField] float hoverHeight;
    Rigidbody rb;
    public Vector3 offset;
    public float lenght = 1.4f;
    private void OnEnable()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<PlayerController>();
        controller.canMove = true;
    }
    private void Update()
    {
        
        bool hitCombined = Physics.Raycast(transform.position + offset, Vector3.down, out RaycastHit Hit, lenght, layerMask);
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
       
                bool snow = Hit.collider?.GetComponent<SnowField>();

                if (snow)
                {
                    rb.useGravity = false;
                    transform.position = Hit.point + Vector3.up * hoverHeight;
                    controller.moveSpeed = snowSpeed;
                }
                    
                else
                rb.useGravity = true;
                controller.moveSpeed = roadSpeed;
            }
        }
        else
        {
            controller.canMove = true;
            rb.drag = 1f;
            controller.moveSpeed = normalSpeed;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(transform.position + offset, Vector3.down * lenght);
    }
}
