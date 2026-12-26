using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject gamePanel;
    public GameObject winPanel;
    public GameObject defaultPanel;

    public TextMeshProUGUI levelTxt;
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetLevelText();
    }

    public void SetLevelText()
    {
        int levelIDX = LevelManager.instance.GetLevelIndex() + 1;
        levelTxt.text = $"Level {levelIDX}";
    }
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
        gamePanel.SetActive(false);
        winPanel.SetActive(true);
    }
}
