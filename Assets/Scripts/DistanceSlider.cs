using UnityEngine;
using UnityEngine.UI;

public class DistanceSlider : MonoBehaviour
{

    public PlayerController playerController;
    public Slider distanceSlider;

    float maxDistance;
    Transform winCubetransform;

    void Start()
    {
        winCubetransform = FindAnyObjectByType<WinCube>().transform;
        if (distanceSlider == null)
            distanceSlider = GetComponent<Slider>();
        GetCurrentPlayer();
        maxDistance = Vector3.Distance(playerController.transform.position, winCubetransform.position);
        distanceSlider.value = 0f; // Set to the minimum value
        UpdateSliderValue();
    }

    private void Update()
    {
        UpdateSliderValue();
    }

    void UpdateSliderValue()
    {
        float distanceToFinish = Vector3.Distance(playerController.transform.position, winCubetransform.position);
        distanceSlider.value = 1f - Mathf.InverseLerp(0f, maxDistance, distanceToFinish);
    }

    private void GetCurrentPlayer()
    {
        playerController = GameManager.instance.currentPlayer;
    }

    private void OnEnable()
    {
        ActionManager.PlayerChanged += GetCurrentPlayer;
    }

    private void OnDisable()
    {
        ActionManager.PlayerChanged -= GetCurrentPlayer;
    }
}