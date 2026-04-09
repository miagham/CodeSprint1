using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public int numberOfCoins = 100;
    public float range = 50f;

    void Start()
    {
        SpawnCoins();
    }

    void SpawnCoins()
    {
        GameManager gm = FindFirstObjectByType<GameManager>();

        for (int i = 0; i < numberOfCoins; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-range, range),
                1,
                Random.Range(-range, range)
            );

            GameObject coin = Instantiate(coinPrefab, randomPos, Quaternion.identity);

            Coin coinScript = coin.GetComponent<Coin>();
            coinScript.gameManager = gm;
        }
    }
}