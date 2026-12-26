using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI placeTxt;

    [SerializeField] Sprite[] bannerSprites;

    public Image bannerImage;
    private void OnEnable()
    {
        ActionManager.LevelComplete += GameCompleted;
    }

    private void OnDisable()
    {
        ActionManager.LevelComplete -= GameCompleted;
    }

    private void GameCompleted()
    {
        switch (GameManager.finishedPlayers)
        {
            case 1:
                bannerImage.sprite = bannerSprites[0];
                placeTxt.text = GameManager.finishedPlayers.ToString() + "st";
                break;

            case 2:
                bannerImage.sprite = bannerSprites[1];
                placeTxt.text = GameManager.finishedPlayers.ToString() + "nd";
                break;

            case 3:
                bannerImage.sprite = bannerSprites[2];
                placeTxt.text = GameManager.finishedPlayers.ToString() + "rd";
                break;  
            default:
                bannerImage.sprite = bannerSprites[3];
                placeTxt.text = GameManager.finishedPlayers.ToString() + "th";
                break;
        }
    }
}
