using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int health = 100;
    [SerializeField]int scoreValue = 50;
    [SerializeField] ParticleSystem hitparticles;
    [SerializeField] bool applyScreenShake;
    [SerializeField] bool isPlayer;
    ScreenShake screenShake;
    AudioManager manager;
    ScoreKeeper scoreKeeper;
    LevelManager levelManager;

    void Start()
    {
        manager = FindAnyObjectByType<AudioManager>();
        screenShake =Camera.main.GetComponent<ScreenShake>();
        scoreKeeper = FindAnyObjectByType<ScoreKeeper>();
        levelManager = FindAnyObjectByType<LevelManager>();

    }
    void OnTriggerEnter2D(Collider2D other)
    {
        DamageDealer damageDealer = other.GetComponent<DamageDealer>();
        if (damageDealer != null)
        {
            TakeDamage(damageDealer.GetDamage());
            PlayHitParticles(); 
            damageDealer.Hit();
            manager.playdamageSFX();
            if(applyScreenShake)
            {
                screenShake.Play();
            } 
        }
    }
    void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }
    void Die()
    {
        if (isPlayer)
        {
            levelManager.LoadGameover();
        }
        else
        {
            scoreKeeper.modifyScore(scoreValue);
        }
        Destroy(gameObject);
    }
    public int GetHealth()
    {
        return health;
    }
    void PlayHitParticles()
    {
        if (hitparticles != null)
        {
            ParticleSystem instance = Instantiate(hitparticles, transform.position, Quaternion.identity);
            Destroy(instance.gameObject, instance.main.startLifetime.constantMax);
        }
    }
}
