using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CoinSpawn : MonoBehaviour
{
    public GameObject coinobject;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnRange = 10f;

    private void Start ()
    {
        InvokeRepeating("SpawnEnemy", 1f, spawnInterval);
    }

    private void SpawnEnemy()
    {
        Vector3 randomPos = new Vector3(
            Random.Range(-spawnRange, spawnRange), 20,
            Random.Range(-spawnRange, spawnRange)
            );
        Instantiate(coinobject, randomPos, Quaternion.identity);
    }









}
