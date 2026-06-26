using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreKeeper : MonoBehaviour
{
    int score = 0;

    static ScoreKeeper instance;
    void Awake()
    {
        ManageSingleton();
    }
    void ManageSingleton()
    {
        if (instance != null)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    public int GetScore()
    {

        return score;
    }
    public void modifyScore(int score)
    {
        this.score += score;
        this.score = Mathf.Clamp(this.score, 0, int.MaxValue);
        print(this.score);
    }
    public void resetScore()
    {
        score = 0;
    }
}
