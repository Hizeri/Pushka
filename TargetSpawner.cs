using UnityEngine;
using System.Collections.Generic;

public class TargetSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private int maxTargets = 10;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private Vector3 spawnArea = new Vector3(15, 5, 15);

    [Header("Target Random Parameters")]
    [SerializeField] private float minMass = 0.3f;
    [SerializeField] private float maxMass = 2f;
    [SerializeField] private float minRadius = 0.1f;
    [SerializeField] private float maxRadius = 0.5f;
    [SerializeField] private float minSpeed = 3f;
    [SerializeField] private float maxSpeed = 8f;

    private List<GameObject> activeTargets = new List<GameObject>();
    private float spawnTimer;

    private void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval && activeTargets.Count < maxTargets)
        {
            SpawnTarget();
            spawnTimer = 0f;
        }

        // Очищаем уничтоженные мишени
        activeTargets.RemoveAll(target => target == null);
    }
    private void SpawnTarget()
    {
        Vector3 spawnPosition = transform.position + new Vector3(
            Random.Range(-spawnArea.x, spawnArea.x),
            Random.Range(1, spawnArea.y),
            Random.Range(-spawnArea.z, spawnArea.z)
        );

        GameObject target = Instantiate(targetPrefab, spawnPosition, Quaternion.identity);
        activeTargets.Add(target);

        TargetController targetController = target.GetComponent<TargetController>();
        if (targetController != null)
        {
            targetController.Initialize(
                Random.Range(minMass, maxMass),
                Random.Range(minRadius, maxRadius),
                Random.Range(minSpeed, maxSpeed),
                transform // Передаем Transform спавнера как центр границ
            );
        }

        Debug.Log($"Spawned target at: {spawnPosition}");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        // Рисуем куб в позиции TargetSpawner
        Gizmos.DrawWireCube(transform.position, spawnArea * 2);

        // Дополнительно рисуем прозрачный куб для наглядности
        Gizmos.color = new Color(0, 1, 0, 0.2f);
        Gizmos.DrawCube(transform.position, spawnArea * 2);
    }
}