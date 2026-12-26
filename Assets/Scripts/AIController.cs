using UnityEngine;
using System.Collections;

public class AIController : MonoBehaviour
{
    [Range(1, 10)]
    public float difficulty;
    public PlayerController[] aiplayerControllers;
    private PlayerType[] aiplayerTypes;
    private float timeBetweenChecks;
    private float timer;

    public PlayerController currentPlayer;
    public bool isSwitching;

    [SerializeField] Transform rayTransform;
    [SerializeField] LayerMask layermask;
    [SerializeField] Vector3 offset;
    public float castDistance; 

    private void Start()
    {
        aiplayerTypes = GameManager.instance.playerTypes;
        SetCheckInterval();
        currentPlayer = aiplayerControllers[0];
    }

    private void Update()
    {
        rayTransform.position = currentPlayer.transform.position + offset;
        SetCheckInterval();
        timer += Time.deltaTime;
        if (timer >= timeBetweenChecks)
        {
            CheckForShapeChange();
            timer = 0f;
        }
    }

    private void SetCheckInterval()
    {
        // Calculate time between checks based on difficulty
        // For difficulty 10: check every frame
        // For difficulty 1: check every 5-10 seconds

        float invertedDifficulty = 11 - difficulty; // Invert the difficulty value
        timeBetweenChecks = Mathf.Lerp(0.1f, 10f, invertedDifficulty / 10f);
    }

    private void CheckForShapeChange()
    {
        Vector3 castDirection = rayTransform.forward;

        if (Physics.Raycast(rayTransform.position, castDirection, out RaycastHit hit, castDistance,~layermask))
        {
            if (hit.collider)
            {
                if (isSwitching)
                    return;
                Debug.Log("Ai hit " + hit.collider.name);
                HandleShapeChange(hit.collider);
            }
        }
        else
        {
            //Debug.Log("Ai hit nothing");
        }
    }

    private void HandleShapeChange(Collider collider)
    {
        string colliderName = collider.name;

        // Perform different actions based on collider names
        switch (colliderName)
        {
            case string name when name.Contains("zhixian"):
                ChangeShape("car");
                break;
            case string name when name.Contains("Xiepo"):
                ChangeShape("plane");
                break;  
            case string name when name.Contains("UPARROW"):
                ChangeShape("plane");
                break; 
            case string name when name.Contains("Spikes"):
                ChangeShape("bike");
                break;
            case string name when name.Contains("Pool"):
                ChangeShape("boat");
                break;
            case string name when name.Contains("Obstacle"):
                ChangeShape("driller");
                break;
            case string name when name.Contains("Fly"):
                ChangeShape("plane");
                break;
            case string name when name.Contains("Block"):
                ChangeShape("player");
                break;
            case string name when name.Contains("Elevator"):
                ChangeShape("player");
                break;
            case string name when name.Contains("UpArrow"):
                ChangeShape("plane");
                break;
            case string name when name.Contains("ClimbCube"):
                ChangeShape("player");
                break;
            case string name when name.Contains("Stairs"):
                ChangeShape("player");
                break;
            case string name when name.Contains("Road"):
                ChangeShape("car");
                break;
            default:
                ChangeShape(GetRandomPlayer());
                break;
        }
    }
    private PlayerType GetRandomPlayer()
    { 
        int random = Random.Range(0, aiplayerTypes.Length);
        return aiplayerTypes[random];
    }
    private void ChangeShape(PlayerType playerType)
    {
        if (currentPlayer.type == playerType)
            return;
        isSwitching = true;
        StartCoroutine(nameof(DeactivateCurrentPlayer), playerType);
    }

    private IEnumerator DeactivateCurrentPlayer(PlayerType type)
    {
        currentPlayer.PlayDestroyAnimation();
        yield return new WaitForSeconds(0.35f);
        currentPlayer.gameObject.SetActive(false);
        ActivateNewPlayer(type);
    }
    private void ActivateNewPlayer(PlayerType type)
    {
        foreach (var controller in aiplayerControllers)
        {
            bool isSameType = controller.type == type;
            bool isActive = controller.gameObject.activeInHierarchy;

            //Debug.Log("CAN Swich "+CanSwitch(controller));
            if (isSameType && !isActive)
            {
      
                ActivateController(controller);
            }
        }
    }
    private void ChangeShape(string tag)
    {
        if (currentPlayer.tag.Contains(tag))
            return;
        foreach (var controller in aiplayerControllers)
        {
            bool isSameType = controller.tag.Contains(tag);
            bool isActive = controller.gameObject.activeInHierarchy;

            //Debug.Log("CAN Swich "+CanSwitch(controller));
            if (isSameType && !isActive && CanSwitch(controller))
            {
                isSwitching = true;
                StartCoroutine(nameof(DeactivateCurrentPlayer), controller);
            }
        }
    } 

    private IEnumerator DeactivateCurrentPlayer(PlayerController controller)
    {
        currentPlayer.PlayDestroyAnimation();
        yield return new WaitForSeconds(0.35f);
        currentPlayer.gameObject.SetActive(false);
        ActivateController(controller);
    }
    private bool CanSwitch(PlayerController controller)
    {
        for(int i=0; i<3; i++)
        {
            if(aiplayerTypes[i] == controller.type)
            {
                return true;
            }
        }
        return false;
    }

    private void ActivateController(PlayerController controller)
    {

        Vector3 castDirection = controller.gameObject.transform.forward; // Use the forward direction or any desired direction
        float castDistance = 3f; // Distance for the cast

        if (Physics.BoxCast(controller.gameObject.transform.position, controller.gameObject.transform.localScale / 2, castDirection, out RaycastHit hit, controller.gameObject.transform.rotation, castDistance))
        {
            if (hit.collider)
            {
                currentPlayer.canMove = false;
                controller.gameObject.transform.position = currentPlayer.transform.position + new Vector3(0f, 0.5f, -0.5f);
            }
        }
        else
        {
            //Debug.Log("Else working");
            controller.gameObject.transform.position = currentPlayer.transform.position;
        }

        currentPlayer = controller;
        isSwitching = false;
        controller.gameObject.transform.rotation = Quaternion.identity;
       
        controller.gameObject.SetActive(true);
        // Instantiate(FXManager.Instance.changeFX, controller.transform);
        controller.PlayRebornAnimation();
        StartCoroutine(nameof(CanMove), controller);
    }
    private IEnumerator CanMove(PlayerController controller)
    {
        yield return new WaitForSeconds(0.35f);
        currentPlayer.canMove = true;
    }
    private void OnDrawGizmos()
    {
        Vector3 castDirection = transform.forward;
        Gizmos.color = Color.red; // Set color for visualization
        Gizmos.DrawRay(rayTransform.position, rayTransform.forward * castDistance);
    }
    private void EnableHumanController()
    {
        aiplayerControllers[0].enabled = true;
    }

    private void OnEnable()
    {
        ActionManager.StartGame += EnableHumanController;
    }
    private void OnDisable()
    {
        ActionManager.StartGame -= EnableHumanController;
    }
}