using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private float value;
    CoinManager coinManager;

    private void Awake()
    {
        coinManager = FindAnyObjectByType<CoinManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Player")
        {
            coinManager.AddCoin();
            Destroy(gameObject);
        }
    }

    //increase value of coin if from a chest
    public void IsChestCoin()
    {
        value += 5;
    }
}
