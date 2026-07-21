using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public Transform[] spawnPoints;

    public int maxCoins = 5;

    void Start()
    {
        SpawnCoins();
    }

    void Update()
    {
        GameObject[] coins = GameObject.FindGameObjectsWithTag("coin");

        if (coins.Length < maxCoins)
        {
            SpawnCoin();
        }
    }

    void SpawnCoins()
    {
        for (int i = 0; i < maxCoins; i++)
        {
            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);

        Instantiate(
            coinPrefab,
            spawnPoints[randomIndex].position,
            Quaternion.identity
        );
    }
}