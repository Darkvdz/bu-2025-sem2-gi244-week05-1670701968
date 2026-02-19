using UnityEngine;

public class WaveController : MonoBehaviour
{
    public Wave currentWave;
    public Transform spawnPoint;
    
    private int currentSpawned = 0;
    private float nextTimeSpawn = 0;
    private float checkEndSpawnTime = 0;

    public float endTimeDelay; 
    void Update()
    {
        var t = Time.time;

        if (t >= nextTimeSpawn && currentSpawned < currentWave.enemiesCount) 
        {
            spawn();
            currentSpawned++;
            nextTimeSpawn = t + currentWave.spawnInterval;   
        }

    }

    public void ChangeWave(Wave wave) 
    {

        print("change Wave");

        currentWave = wave;

        currentSpawned = 0;
        //During InWave
        nextTimeSpawn = Time.time + currentWave.spawnInterval;

        //During Wave
        checkEndSpawnTime = Time.time + currentWave.waveInterval;
    }
    
    public bool IsComplete() 
    {
        return ((currentSpawned >= currentWave.enemiesCount) && Time.time >= checkEndSpawnTime);
    }

    public void spawn() 
    {
        int enemyIndex = Random.Range(0, currentWave.enemies.Length);
        float randomPositionZ = Random.Range(-Camera.main.orthographicSize + 3, Camera.main.orthographicSize - 3);

        Instantiate(currentWave.enemies[enemyIndex], new Vector3(spawnPoint.position.x, 0, randomPositionZ), currentWave.enemies[enemyIndex].transform.rotation);
    }

}
