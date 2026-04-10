using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameManager gameManager;
    public float range = 10f;
    bool isCollected = false;
    void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (gameManager == null)
        {
            Debug.LogError("GameManager is NULL on collision!");
            return;
        }

        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();

            if (player != null)
            {
                gameManager.AddScore(1, player.playerID);
            }

            Respawn();
        }
        else if (other.CompareTag("Bot"))
        {
            gameManager.AddBotScore(1);
            Respawn();
        }
    }

    public void Respawn()
    {
        transform.position = new Vector3(
            Random.Range(-range, range),
            1,
            Random.Range(-range, range)
        );
    }
}