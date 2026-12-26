using UnityEngine;

public class BikeController : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] LayerMask stepsLayer;
    public float speed;
    PlayerController controller;

    [SerializeField] Transform raytransform;
    [SerializeField] float rayLength;
    private void OnEnable()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<PlayerController>();
    }
    private void Update()
    {
        if (Physics.Raycast(raytransform.position, raytransform.forward, out RaycastHit hit, rayLength, stepsLayer))
        {
            if(hit.collider.TryGetComponent(out PoolField pool))
            {
                controller.canMove = true;
                controller.moveSpeed = 90;
            }
            if (hit.collider.CompareTag("Wall"))
                controller.canMove = false;
            //Debug.Log("Car Hit SomeThing");
        }
        else
        {
            Debug.Log("Bike Hit Nothing");
            controller.canMove = true;
            controller.moveSpeed = speed;
        }
    }
    private void OnDrawGizmos()
    {
        //Physics.Raycast(transform.position, Vector3.forward, out RaycastHit hit, 2f);
        Gizmos.DrawRay(raytransform.position, raytransform.forward * rayLength);
    }
}
