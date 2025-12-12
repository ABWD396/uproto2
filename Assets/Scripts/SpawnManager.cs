using UnityEngine;
using UnityEngine.Android;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    public GameObject[] aggressivePrefabs;
    public PlayerController player;

    private float spawnRangeX = 20;
    private float spawnRangeZ = 12;
    private float spawnPosZ = 20;
    private float spawnPosX = 20;

    private float startDelay = 2.0f;
    private float spawnInterval = 1.5f;

    private float spawnAggressiveInterval = 1.5f;
    private float spawnAggressiveRange = 1f;

    private void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval);
        Invoke("SpawnAggressiveAnimal", spawnAggressiveInterval);
    }
    void SpawnRandomAnimal()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ);
        int animalIndex = Random.Range(0, animalPrefabs.Length);
        Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation)
            .GetComponent<DestroyOutOfBounds>().player = player;
    }

    void SpawnAggressiveAnimal()
    {
        int side = Random.Range(0, 2) == 0 ? -1 : 1;
        Vector3 spawnPos = new Vector3(spawnPosX * side, 0, Random.Range(0, spawnRangeZ));

        int animalIndex = Random.Range(0, aggressivePrefabs.Length);
        var spawnedAnimal = Instantiate(aggressivePrefabs[animalIndex], spawnPos, aggressivePrefabs[animalIndex].transform.rotation);
        spawnedAnimal.tag = "Aggressive";
        spawnedAnimal.transform.Rotate(Vector3.up, 90 * side);

        Invoke("SpawnAggressiveAnimal", Random.Range(spawnAggressiveInterval, spawnAggressiveInterval + spawnAggressiveRange));
    }
}
