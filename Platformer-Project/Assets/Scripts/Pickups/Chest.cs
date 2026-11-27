using UnityEngine;

public class Chest : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private float coinSpawnHeight = 1.5f;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void OpenChest()
    {
        anim.SetTrigger("IsOpen");
        Instantiate(coinPrefab, transform.position + Vector3.up * coinSpawnHeight, Quaternion.identity);
        Coin coin = coinPrefab.GetComponent<Coin>();
        coin.IsChestCoin(); //increases value of coin since it is from a chest
    }
}
