using UnityEngine;

public class BigCloudSpawner : MonoBehaviour
{
    public GameObject cloudPrefab;
    public float spawnInterval = 8f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnCloud), 0f, spawnInterval);
    }

    void SpawnCloud()
    {
        Instantiate(
            cloudPrefab,
            transform.position,
            Quaternion.identity
        );
    }
}
