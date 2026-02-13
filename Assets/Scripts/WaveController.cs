using UnityEngine;

public class WaveController : MonoBehaviour
{
    public Wave currentWave;
    public Transform[] spawnPoints;

    private int enenmySpawned = 0;
    private float nextSpawnTime = 0;

    void Update()
    {
        var t = Time.time;
        if (t > nextSpawnTime && enenmySpawned < currentWave.enenmyCount)
        {
            Spawn();
            enenmySpawned += 1;
            nextSpawnTime = Time.time + currentWave.spawnInterval;
        }
    }
    void Spawn()
    {
        //animalIndex = Random.Range(0, animalPrefabs.Length);
        //Vector3 spawnPos = new(
        // Random.Range(-spawnRangeX, spawnRangeX),
        //transform.position.y,
        // transform.position.z
        //);
        // Instantiate(
        //animalPrefabs[animalIndex],
        // spawnPos,
        // animalPrefabs[animalIndex].transform.rotation
        //);
        int enemyIndex = Random.Range(0, currentWave.enenmyPrefabs.Length);
        int spawnPointIndex = Random.Range(0, spawnPoints.Length);
        Instantiate(
            currentWave.enenmyPrefabs[enemyIndex],
            spawnPoints[spawnPointIndex].position,
            currentWave.enenmyPrefabs[enemyIndex].transform.rotation
            );
    }
}