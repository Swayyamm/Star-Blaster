using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelManager : MonoBehaviour
{
    ScoreKeeper scoreKeeper;
    void Awake()
    {
        scoreKeeper=FindAnyObjectByType<ScoreKeeper>();
    }
    float delayTime = 1f;
    public void LoadGameover()
    {
        StartCoroutine(WaitandLoad("GameOver", delayTime));
    }
    public void LoadMainMenu()
    {
        StartCoroutine(WaitandLoad("MainMenu", delayTime));
    }
    public void Loadgame()
    {
        StartCoroutine(WaitandLoad("GameScene", delayTime));
        scoreKeeper.resetScore();
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    IEnumerator WaitandLoad(string scenename, float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        SceneManager.LoadScene(scenename);
    }
}
