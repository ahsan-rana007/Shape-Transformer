using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleDestruction : MonoBehaviour
{
    public ObstacleTypes obstacleTypes;
    private void OnCollisionEnter(Collision collision)
    {
        var driller = collision.gameObject.GetComponent<DrillerController>();

        if (driller)
        {
            Destruct();
        }
    }
    public void Destruct()
    {
        GameObject fx = CheckObstacleType();
        GameObject fxInstance = Instantiate(fx);
        fxInstance.transform.position = transform.position;
        gameObject.SetActive(false);
    }

    public GameObject CheckObstacleType()
    {
        switch (obstacleTypes)
        {
            case ObstacleTypes.WoodBox:
                return FXManager.Instance.woodBoxFX;
            case ObstacleTypes.Rock:
                return FXManager.Instance.rockFX;
        }
        return null;
    }
}
