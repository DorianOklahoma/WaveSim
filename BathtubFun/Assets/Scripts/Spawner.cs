using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Spawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public Transform anchor;
    public GameObject spawnPrefab;
    
    public float minRadius = 5f;
    public float maxRadius = 15f;
    
    public float spawnInterval = 0.5f;
    public int maxObjects = 20;
    
    public float minHeightOffset = -10f;
    public float maxHeightOffset = -5f;

    private int spawnedCount = 0;
    private Coroutine spawnCoroutine;

    void Start()
    {
        if (anchor == null)
        {
            anchor = transform;
            Debug.LogWarning("Spawner: No anchor assigned, using this GameObject's transform.");
        }
        
        if (spawnPrefab == null)
        {
            Debug.LogError("Spawner: No spawnPrefab assigned! Please assign a prefab in the inspector.");
            return;
        }

        StartSpawning();
    }

    public void StartSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
        }
        
        spawnedCount = 0;
        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (spawnedCount < maxObjects)
        {
            SpawnOneObject();
            spawnedCount++;
            yield return new WaitForSeconds(spawnInterval);
        }
        
        spawnCoroutine = null;
    }

    private void SpawnOneObject()
    {
        if (anchor == null || spawnPrefab == null) return;

        float angle = Random.Range(0f, Mathf.PI * 2f);
        float distance = Random.Range(minRadius, maxRadius);
        
        Vector3 anchorPos = anchor.position;
        
        float x = anchorPos.x + Mathf.Cos(angle) * distance;
        float z = anchorPos.z + Mathf.Sin(angle) * distance;
        
        float y = anchorPos.y + Random.Range(minHeightOffset, maxHeightOffset);
        
        Vector3 spawnPos = new Vector3(x, y, z);
        
        Instantiate(spawnPrefab, spawnPos, Quaternion.identity);
    }
}