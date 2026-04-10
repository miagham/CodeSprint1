using UnityEngine;

public class BotController : MonoBehaviour
{
    public float speed = 5f;
    private Transform targetCoin;

    void Update()
    {
        if (!GameManager.instance.canMove) return;

        if (targetCoin == null)
        {
            FindClosestCoin();
        }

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
        if (targetCoin == null) return;

        Vector3 moveDir = (targetCoin.position - transform.position).normalized;

        transform.position += moveDir * speed * Time.deltaTime;

        if (moveDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 2f * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, targetCoin.position) < 1f)
        {
            targetCoin = null;
        }
    }
}