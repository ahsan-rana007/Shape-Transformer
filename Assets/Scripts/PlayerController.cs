using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody _rb;
    [SerializeField]
    public Animator animator;
    public PlayerType type;
    public float moveSpeed;
    public bool canMove;

    int destroy = Animator.StringToHash("Destroy");
    int reborn = Animator.StringToHash("Reborn");

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
        _rb = GetComponent<Rigidbody>();
       
    }
    private void OnEnable()
    {
        canMove = true;
        animator = GetComponentInChildren<Animator>();
    }
    private void FixedUpdate()
    {
        if (canMove)
        {
            //Vector3 newPosition = transform.position + transform.forward * moveSpeed * Time.deltaTime;
           // _rb.MovePosition(newPosition);
            // Vector3 velocity = transform.rotation * new Vector3(0, 0, );
             _rb.velocity = new Vector3(_rb.velocity.x, _rb.velocity.y, Time.deltaTime * moveSpeed);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out WinCube cube))
            return;
        Debug.Log("You have won");
        GameManager.finishedPlayers++;
        Debug.Log(GameManager.finishedPlayers);
        if (!transform.parent.TryGetComponent(out AIController controller))
            ActionManager.LevelComplete?.Invoke();
        else if (controller)
            controller.enabled = false;
        enabled = false;
    }

    public void PlayDestroyAnimation()
    {
        animator.SetTrigger(destroy);
    }

    public void PlayRebornAnimation()
    {
        animator.SetTrigger(reborn);
    }
}
