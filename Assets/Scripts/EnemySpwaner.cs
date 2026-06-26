using System.Collections;
using UnityEngine;

public class EnemySpwaner : MonoBehaviour
{
    [SerializeField] WaveConfigSO[] waveConfigs;
    [SerializeField] bool isLooping; 
    WaveConfigSO currentwave;
    [SerializeField] float timeBetweenWaves = 1f;
    


    void Start()
    {
        StartCoroutine(SpwanEnemies());
    }

    IEnumerator SpwanEnemies()
    {
        do
        {
            foreach (WaveConfigSO wave in waveConfigs)
            {
                currentwave = wave;
                for (int i = 0; i < currentwave.GetEnemyCount(); i++)
                {
                    Instantiate(currentwave.GetEnemyPrefab(i), currentwave.GetStartingWaypoint().position, Quaternion.identity, transform);
                    yield return new WaitForSeconds(currentwave.GetRandomSpawnTime());
                }
                // Wait for the time between waves before starting the next wave
                yield return new WaitForSeconds(timeBetweenWaves);

            }
        } while (isLooping);
    }
    public WaveConfigSO GetCurrentwave()
    {
        return currentwave;
    }
   
}
