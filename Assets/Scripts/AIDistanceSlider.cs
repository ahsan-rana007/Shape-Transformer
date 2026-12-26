using UnityEngine;
using UnityEngine.UI;

public class AIDistanceSlider : MonoBehaviour
{
    public Transform aiRayTransform;
    public Slider distanceSlider;

    float maxDistance;
    Transform winCubetransform;

    void Start()
    {
        winCubetransform = FindAnyObjectByType<WinCube>().transform;
        if (distanceSlider == null)
            distanceSlider = GetComponent<Slider>();
        maxDistance = Vector3.Distance(aiRayTransform.position, winCubetransform.position);
        distanceSlider.value = 0f; // Set to the minimum value
        UpdateSliderValue();
    }

    private void Update()
    {
        UpdateSliderValue();
    }

    void UpdateSliderValue()
    {
        float distanceToFinish = Vector3.Distance(aiRayTransform.position, winCubetransform.position);
        distanceSlider.value = 1f - Mathf.InverseLerp(0f, maxDistance, distanceToFinish);
    }
}
