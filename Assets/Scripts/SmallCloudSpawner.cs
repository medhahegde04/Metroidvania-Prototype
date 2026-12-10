using UnityEngine;

public class SmallCloudSpawner : MonoBehaviour
{
    public GameObject[] cloudPrefabs;
    public float spawnInterval = 10f;
    public float verticalRange = 3f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnCloud), 0f, spawnInterval);
    }

    void SpawnCloud()
    {
        int randomIndex = Random.Range(0, cloudPrefabs.Length);
        float randomY = Random.Range(-verticalRange, verticalRange);

        Vector3 spawnPosition = transform.position + Vector3.up * randomY;
        Instantiate(cloudPrefabs[randomIndex], spawnPosition, Quaternion.identity);
    }
}
