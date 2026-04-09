using UnityEngine;

public class BotController : MonoBehaviour
{
    public float speed = 5f;
    private Transform targetCoin;

    void Update()
    {
        if (!GameManager.instance.canMove) return;

        FindClosestCoin();

        if (targetCoin != null)
        {
            MoveToCoin();
        }
    }
    void FindClosestCoin()
    {
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");

        float closestDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (GameObject coin in coins)
        {
            float distance = Vector3.Distance(transform.position, coin.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = coin.transform;
            }
        }
        targetCoin = closest;
    }
    void MoveToCoin()
    {
        Vector3 direction = (targetCoin.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }
   
}