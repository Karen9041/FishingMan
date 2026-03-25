using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    public FishPoolManager pool;
    public FishData[] allFishTypes;
    public float spawnInterval = 2f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnFishFromPool), 1f, spawnInterval);
    }

    private void SpawnFishFromPool()
    {
        GameObject fish = pool.GetFish();
        fish.transform.position = new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f));

        var fishScript = fish.GetComponent<Fish>();
        var randomFishData = allFishTypes[Random.Range(0, allFishTypes.Length)];
        fishScript.OnSpawn(randomFishData);
    }
}
