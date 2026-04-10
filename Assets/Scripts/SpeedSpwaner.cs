using System.Collections;
using UnityEngine;

public class SpeedSpawner : MonoBehaviour
{
    public GameObject speedPrefab;
    public float spawnRange = 10f;
    public float spawnDelay = 12f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            GameObject speed = GameObject.FindGameObjectWithTag("Speed");

            if (speed == null)
            {
                SpawnSpeed();
            }

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void SpawnSpeed()
    {
        Vector3 randomPos = new Vector3(
            Random.Range(-spawnRange, spawnRange),
            1,
            Random.Range(-spawnRange, spawnRange)
        );

        Instantiate(speedPrefab, randomPos, Quaternion.identity);
    }
}