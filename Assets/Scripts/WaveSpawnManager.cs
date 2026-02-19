using UnityEngine;

public class WaveSpawnManager : MonoBehaviour
{
    public Wave[] waveConfigs;
    public WaveController waveController;

    private int currentWaveIndex = 0;
    private int waveEndTime = 0;

    private void Start()
    {
        waveController.ChangeWave(waveConfigs[0]);
    }

    private void Update()
    {
        if (waveController.IsComplete())
        {
            currentWaveIndex++;
            if (currentWaveIndex < waveConfigs.Length)
            {
                waveController.ChangeWave(waveConfigs[currentWaveIndex]);
            }
            else
            {
                print("Complete all wave");
            }


        }
    }

}