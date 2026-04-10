using System.Collections;
using UnityEngine;

public class MagnetSpawner : MonoBehaviour
{
    public GameObject magnetPrefab;
    public float spawnRange = 10f;
    public float spawnDelay = 10f;

    public int maxMagnets = 2;
    private int currentCount = 0;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            GameObject[] magnets = GameObject.FindGameObjectsWithTag("Magnet");

            if (magnets.Length < 2)
            {
                SpawnMagnet();
            }

            yield return new WaitForSeconds(spawnDelay);
        }
    }
    void SpawnMagnet()
    {
        if (currentCount >= maxMagnets) return;

        Vector3 randomPos = new Vector3(
            Random.Range(-spawnRange, spawnRange),
            1,
            Random.Range(-spawnRange, spawnRange)
        );

        Instantiate(magnetPrefab, randomPos, Quaternion.identity);
        currentCount++;
    }
}