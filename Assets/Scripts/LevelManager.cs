using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    private void Awake()
    {
        instance = this;
    }

    public int GetLevelIndex()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        //if(ISManager.instance)ISManager.ShowInterstitialAds();
        Debug.Log("int ad show here");
        var lvl = SceneManager.GetActiveScene().buildIndex + 1;
        if (lvl > SceneManager.sceneCountInBuildSettings - 1)
        {
            PlayerPrefs.SetInt("Level",1);
            lvl = Random.Range(3, SceneManager.sceneCountInBuildSettings - 1);
        }
            
        SceneManager.LoadScene(lvl);
    }
}
