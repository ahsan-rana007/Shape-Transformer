using UnityEngine;
using UnityEngine.UI;

public class ChangeButtonBG : MonoBehaviour
{
    [SerializeField] Sprite selectedIMG;
    Button button;
    Image img;
    private void Start()
    {
        button = GetComponent<Button>();
        img = GetComponent<Image>();

        button.onClick.AddListener(ChangeBG);
    }

    public void ChangeBG()
    {
        PlayClickSound();
        if (img.sprite == selectedIMG)
        {
            return;
        }
        GameManager.instance.ChangeButtonBG();
        img.sprite = selectedIMG;
        //transform.localScale = new Vector3(2.2f, 2.2f, 2.2f);
    }

    private void PlayClickSound()
    {
        SoundManager.instance.PlaySound(sound: SoundManager.Sounds.buttonClick);
    }

}
