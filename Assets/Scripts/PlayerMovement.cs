using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public int playerID;

    public bool magnetActive = false;
    public float magnetRadius = 5f;

    public Renderer playerRenderer;
    public Color normalColor = Color.white;
    public Color magnetColor = Color.yellow;

    void Update()
    {
        if (!GameManager.instance.canMove) return;
        if (magnetActive)
        {
            AttractCoins();
        }

        float moveX = 0f;
        float moveZ = 0f;

        if (playerID == 2)
        {
            if (Input.GetKey(KeyCode.LeftArrow)) moveX = -1;
            if (Input.GetKey(KeyCode.RightArrow)) moveX = 1;
            if (Input.GetKey(KeyCode.UpArrow)) moveZ = 1;
            if (Input.GetKey(KeyCode.DownArrow)) moveZ = -1;
        }

       
        if (playerID == 1)
        {
            if (Input.GetKey(KeyCode.A)) moveX = -1;
            if (Input.GetKey(KeyCode.D)) moveX = 1;
            if (Input.GetKey(KeyCode.W)) moveZ = 1;
            if (Input.GetKey(KeyCode.S)) moveZ = -1;
        }

        transform.Translate(new Vector3(moveX, 0, moveZ) * speed * Time.deltaTime);
    }

    public void ActivateMagnet(float duration)
    {
        StartCoroutine(MagnetRoutine(duration));
    }

    IEnumerator MagnetRoutine(float duration)
    {
        magnetActive = true;

        if (playerRenderer != null)
            playerRenderer.material.color = magnetColor;

        yield return new WaitForSeconds(duration);

        magnetActive = false;

        if (playerRenderer != null)
            playerRenderer.material.color = normalColor;
    }

    void CollectCoin(GameObject coin)
    {
        GameManager.instance.AddScore(1, playerID);

        Coin coinScript = coin.GetComponent<Coin>();
        if (coinScript != null)
        {
            coinScript.Respawn(); 
        }
    }

    void AttractCoins()
    {
        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, magnetRadius);

        foreach (Collider obj in nearbyObjects)
        {
            if (obj.CompareTag("Coin"))
            {
                float distance = Vector3.Distance(transform.position, obj.transform.position);

                // pull coin
                obj.transform.position = Vector3.MoveTowards(
                    obj.transform.position,
                    transform.position,
                    12f * Time.deltaTime
                );

                // SNAP collect
                if (distance < 1.2f)
                {
                    CollectCoin(obj.gameObject);
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Magnet"))
        {
            ActivateMagnet(10f);
            Destroy(other.gameObject);
        }
    }
}