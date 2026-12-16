using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class MeteorSpawner : MonoBehaviour
{
    [SerializeField] BoxCollider spawnArea;
    [SerializeField] GameObject meteorPrefab;

    [SerializeField] float spawnHeight = 20f;
    [SerializeField] float minSpawnTime = 1f;
    [SerializeField] float maxSpawnTime = 4f;

    float timer;
    float nextSpawn;

    void Start()
    {
        SetNextSpawn();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextSpawn)
        {
            SpawnMeteor();
            timer = 0f;
            SetNextSpawn();
        }
    }

    void SetNextSpawn()
    {
        nextSpawn = Random.Range(minSpawnTime, maxSpawnTime);
    }

    void SpawnMeteor()
    {
        Bounds bounds = spawnArea.bounds;

        Vector3 randomPosition = new Vector3(Random.Range
            (bounds.min.x, bounds.max.x), Random.Range(bounds.min.y, bounds.max.y), 
            Random.Range(bounds.min.z, bounds.max.z));

        Instantiate(meteorPrefab, randomPosition, Quaternion.identity);
    }
}
