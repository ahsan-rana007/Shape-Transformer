using UnityEngine;

public class Balloon : MonoBehaviour
{
    [SerializeField] GameObject popFX;
    [SerializeField] GameObject balloon;
    private void Start()
    {
        popFX = transform.GetChild(0).gameObject;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(!other.gameObject.transform.parent.TryGetComponent(out AIController controller))
        {
            AudioSource audio = SoundManager.instance.PlaySound(SoundManager.Sounds.balloonPOP);
            audio.volume = 0.1f;
        }
        popFX.SetActive(true);
        balloon.SetActive(false);
        GetComponent<BoxCollider>().enabled = false;
    }
}
