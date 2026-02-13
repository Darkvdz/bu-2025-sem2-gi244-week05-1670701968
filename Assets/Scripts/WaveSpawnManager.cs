using UnityEngine;

public class WaveSpawnManager : MonoBehaviour
{
    public Wave[] waveConfigs;
    public WaveController waveController;

    private int currentWaveIndex = 0;
    private float waveEndTime;

    void Start()
    {
        waveController.ChageWave(waveConfigs[0]);
    }

    void Update()
    {
        if (waveController.IsCompleted())
        {
            currentWaveIndex++;
            if (currentWaveIndex < waveConfigs.Length)
            {
                waveController.ChageWave(waveConfigs[currentWaveIndex]);
            }
            else
            {
                Debug.Log("All Done");
            }
        }
    }
        
    
}