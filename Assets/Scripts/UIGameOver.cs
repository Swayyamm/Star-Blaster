using UnityEngine;
using TMPro;

public class UIGameOver : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    

    ScoreKeeper scoreKeeper;

    private void Awake()
    {
        scoreKeeper=FindAnyObjectByType<ScoreKeeper>();
    }
    private void Start()
    {
        scoreText.text=scoreKeeper.GetScore().ToString();
    }

}
