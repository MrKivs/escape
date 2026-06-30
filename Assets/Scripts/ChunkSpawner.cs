using System.Collections.Generic;
using UnityEngine;

public class ChunkSpawner : MonoBehaviour
{
    public GameObject[] chunkPrefabs;
    public Transform playerTransform;

    // Math variables for procedural chunk generation
    private float spawnZ = 0f;
    public float chunkLength = 54f; // Made public so it can be tweaked in the Editor
    private int amountOfChunksOnScreen = 5; // Increased to push the horizon further back

    // Tracking list for memory management
    private List<GameObject> activeChunks = new List<GameObject>();

    void Start()
    {
        // Safety checks
        if (playerTransform == null)
        {
            Debug.LogError("Player Transform missing! Assign it in the Inspector.");
            return;
        }

        if (chunkPrefabs == null || chunkPrefabs.Length == 0)
        {
            Debug.LogError("No chunk prefabs assigned! Add them in the Inspector.");
            return;
        }

        // Spawn starting chunks
        SpawnChunk(0);
        for (int i = 1; i < amountOfChunksOnScreen; i++)
        {
            SpawnChunk(Random.Range(0, chunkPrefabs.Length));
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.currentMode == GameManager.GameMode.Maze)
        {
            // Do not spawn infinite chunks in maze mode
            return;
        }

        if (activeChunks.Count == 0) return;

        // Calculate the absolute safe point to delete a chunk (10 units past its end)
        float safeDeleteThreshold = activeChunks[0].transform.position.z + chunkLength + 10f;

        // If the player has safely crossed the threshold onto the next chunks
        if (playerTransform.position.z > safeDeleteThreshold)
        {
            SpawnChunk(Random.Range(0, chunkPrefabs.Length));
            DeleteOldestChunk();
        }
    }

    void SpawnChunk(int prefabIndex)
    {
        GameObject newChunk = Instantiate(
            chunkPrefabs[prefabIndex],
            Vector3.forward * spawnZ,
            Quaternion.identity
        );

        activeChunks.Add(newChunk);
        spawnZ += chunkLength;
    }

    void DeleteOldestChunk()
    {
        if (activeChunks.Count == 0) return;

        Destroy(activeChunks[0]);
        activeChunks.RemoveAt(0);
    }
}