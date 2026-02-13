
using System;
using UnityEngine;

[Serializable]
public class Wave
{
    public GameObject[] enenmyPrefabs;
    public int enenmyCount;
    public float spawnInterval = 1.5f;
    public float waveInterval = 5f;
}