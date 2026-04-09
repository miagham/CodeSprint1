using UnityEngine;

public class CoinSpin : MonoBehaviour
{
    public float spinSpeed = 200f;

    void Update()
    {
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
    }
}