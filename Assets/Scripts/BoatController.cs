using UnityEngine;

public class BoatController : MonoBehaviour
{
    Rigidbody rb;
    public Vector3 offset;
    public float lenght;
    public float hoverHeight;
    public float pondhoverHeight;

    [SerializeField] float poolSpeed;

    public LayerMask layer;
    PlayerController playerController;

    bool canMove;
    private void OnEnable()
    {
        canMove = true;
        rb = GetComponent<Rigidbody>();
        playerController = GetComponent<PlayerController>();
        ResetConstrains();
    }
    private void Update()
    {
        if (!canMove)
        {
            return;
        }
        if (Physics.Raycast(transform.position + offset, Vector3.down, out RaycastHit hit, lenght, layer))
        {
            var pool = hit.collider.GetComponent<PoolField>();
            var pond = hit.collider.GetComponent<PondField>();
            if (pond)
            {
                transform.position = hit.point + Vector3.up * pondhoverHeight;
            }
            if (pool)
            {
                rb.drag = 0;
                Debug.Log("Hit collidre"+ hit.collider);
                playerController.moveSpeed = poolSpeed;
                rb.useGravity = false;
                transform.position = hit.point + Vector3.up * hoverHeight;
                playerController.canMove = true;
                ResetConstrains();
            }
         
        }
        else
        {
            rb.velocity = new Vector3(rb.velocity.x, rb.velocity.y, 0f);
            rb.useGravity = true;
            playerController.canMove = false;
            
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        //var pool = collision.collider.GetComponent<PoolField>();
        //if (!pool)
        //{
        //    rb.velocity = new Vector3(rb.velocity.x, rb.velocity.y, 0f);
        //}
        if (collision.gameObject.CompareTag("Slope"))
        {
            canMove = false;
            Debug.Log("boat hit pool slope");
            playerController.canMove = false;
            rb.velocity = new Vector3(rb.velocity.x,rb.velocity.y,0f);
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    private void ResetConstrains()
    {
        rb.constraints = RigidbodyConstraints.None;
        rb.constraints = RigidbodyConstraints.FreezePositionY;
        rb.constraints = RigidbodyConstraints.FreezePositionZ;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }
    private void OnDrawGizmos()
    {
        //Physics.Raycast(transform.position, Vector3.forward, out RaycastHit hit, 2f);
        Debug.DrawRay(transform.position + offset, Vector3.down, color: Color.blue, lenght);
    }
}
