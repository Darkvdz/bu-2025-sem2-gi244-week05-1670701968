
using System;
using UnityEngine;
[Serializable]

public class Wave
{
    public GameObject[] enemyPrefabs;

    //How much enemy in each wave
    public int enemyCount;

    //Duration Spawn
    public float spawnInterval = 1f;

    //Time of Wave
    public float waveInterval = 5f;
}