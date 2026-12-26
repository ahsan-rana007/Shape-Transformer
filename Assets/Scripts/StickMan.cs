using UnityEngine;

public class StickMan : MonoBehaviour
{

    public void RunAgain()
    {
        GetComponentInParent<PlayerController>().canMove = true;
    }
}
