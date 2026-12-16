using System;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class Spa : MonoBehaviour
{
    public GameObject obstaclePrefab;
    private Vector3 spawnPos = new Vector3(25, 0, 0);
    private float startDelay = 2;
    private float repeatRate = 2; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
    }
}
void SpawnObstacle()
{
    Instantiate(obstaclePrefab, spawnPos, obstaclePrefab.transform.rotation);
}