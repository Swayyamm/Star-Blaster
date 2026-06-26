using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.UIElements;
using TMPro;


public class Uiupdater : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] Slider hpslider;
    [SerializeField] Health playerhealth;

    [Header("Score")]
    [SerializeField] TextMeshProUGUI scoreText;
    ScoreKeeper scoreKeeper;

    void Start()
    {
        HealthUpdate(playerhealth);
        scoreKeeper = FindAnyObjectByType<ScoreKeeper>(); 
    }
    private void Update()
    {
        scoreText.text = scoreKeeper.GetScore().ToString("000000000");  
        hpslider.value = playerhealth.GetHealth();
    }
    void HealthUpdate(Health health)
    {
        hpslider.maxValue = health.GetHealth();
    }



}
