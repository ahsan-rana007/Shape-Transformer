using UnityEngine;

public class FXManager : MonoBehaviour
{
    public static FXManager Instance;

    public GameObject rockFX;
    public GameObject woodBoxFX;
    public GameObject changeFX;
    public GameObject[] winParticle;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        winParticle = FindAnyObjectByType<WinCube>().winParticleEffect;
    }
    public void PlayWinParticleEffect()
    {
        foreach(GameObject ps in winParticle)
        {
            ps.SetActive(true);
        }
    }
}
