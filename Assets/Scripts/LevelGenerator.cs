using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject nestPrefab;

    [Header("Spawn Area")]
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(25f, 25f);
    [SerializeField] private float minimumDistanceBetweenNests = 4f;

    [Header("Difficulty")]
    [SerializeField] private int startNestCount = 3;
    [SerializeField] private int maxNestCount = 20;

    private readonly List<GameObject> spawnedObjects = new();

    public void GenerateLevel(int level)
    {
        ClearLevel();

        // Every 2 levels add 1 more nest
        int nestCount = startNestCount + (level / 2);
        nestCount = Mathf.Clamp(nestCount, startNestCount, maxNestCount);

        List<Vector3> usedPositions = new();

        for (int i = 0; i < nestCount; i++)
        {
            Vector3 pos = GetRandomPosition(usedPositions);

            if (pos != Vector3.zero)
            {
                GameObject nest = Instantiate(
                    nestPrefab,
                    pos,
                    Quaternion.identity,
                    transform);

                spawnedObjects.Add(nest);
                usedPositions.Add(pos);
            }
        }

        Debug.Log($"Level {level} Generated ({nestCount} Nests)");
    }

    public void ClearLevel()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }

        spawnedObjects.Clear();
    }

    private Vector3 GetRandomPosition(List<Vector3> usedPositions)
    {
        const int maxAttempts = 50;

        for (int i = 0; i < maxAttempts; i++)
        {
            Vector3 pos = transform.position +
                new Vector3(
                    Random.Range(-spawnAreaSize.x / 2f, spawnAreaSize.x / 2f),
                    0,
                    Random.Range(-spawnAreaSize.y / 2f, spawnAreaSize.y / 2f));

            bool valid = true;

            foreach (Vector3 p in usedPositions)
            {
                if (Vector3.Distance(pos, p) < minimumDistanceBetweenNests)
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
                return pos;
        }

        return Vector3.zero;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(spawnAreaSize.x, 0.1f, spawnAreaSize.y));
    }
#endif
}