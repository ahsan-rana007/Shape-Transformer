using UnityEngine;
using UnityEngine.SceneManagement;
public class StartScene : MonoBehaviour
{
    private void Start()
    {
        var lvl = PlayerPrefs.GetInt("Level", 0) == 0 ? 1 : Random.Range(3, SceneManager.sceneCountInBuildSettings - 1);
        SceneManager.LoadScene(lvl);
    }
}
