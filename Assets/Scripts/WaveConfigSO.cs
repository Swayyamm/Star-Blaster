using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "new WaveConfig")]
public class WaveConfigSO : ScriptableObject
{
    [SerializeField] GameObject[] enemyPrefab;
    [SerializeField] Transform pathPrefab;
    [SerializeField] float enemyMoveSpeed=5f;
    [SerializeField] float timeBetweenSpawns = 1f;
    [SerializeField] float spawnTimeVariance = 0f;
    [SerializeField] float minimumSpawnTime = 0.2f;

    public Transform GetStartingWaypoint()
    {
        return pathPrefab.GetChild(0);
    }

    public float GetEnemyMoveSpeed()
    {
        return enemyMoveSpeed;
    }
    public Transform[] GetWaypoints()
    {
        Transform[] waypoints = new Transform[pathPrefab.childCount];
        for (int i = 0; i < pathPrefab.childCount; i++)
        {
            waypoints[i] = pathPrefab.GetChild(i);
        } 
        return waypoints;
    }
    public int GetEnemyCount()
    {
        return enemyPrefab.Length;
    }
    public GameObject GetEnemyPrefab(int index)
    {
        return enemyPrefab[index];
    }
    public float GetRandomSpawnTime()
    {
        float spawntime=Random.Range(timeBetweenSpawns - spawnTimeVariance, timeBetweenSpawns + spawnTimeVariance);
        spawntime = Mathf.Clamp(spawntime, minimumSpawnTime, float.MaxValue);
        return spawntime;
    }
    
}

