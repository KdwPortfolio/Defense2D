using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform spawnPoint;

    Vector3 spawnPos;

    void Start()
    {
        spawnPos = new Vector3(spawnPoint.position.x - 0.5f, -1f, 0f);
    }

    public void StartSpawn(Queue<SpawnData> spawnData)
    {
        if (spawnData == null || spawnData.Count == 0)
            return;

        StartCoroutine(SpawnRoutine(spawnData));
    }

    private IEnumerator SpawnRoutine(Queue<SpawnData> spawnData)
    {
        while (spawnData.Count > 0)
        {
            SpawnData spawn = spawnData.Dequeue();
            GameObject prefab = FindEnemyPrefab(spawn.unitName);

            if (prefab == null)
            {
                Debug.LogWarning("프리팹을 찾을 수 없음: " + spawn.unitName);
                yield return new WaitForSeconds(spawn.spawnDelay);
                continue;
            }

            GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);
            Debug.Log(spawn.unitName + " 소환 / " + spawn.spawnDelay + "초 대기");

            yield return new WaitForSeconds(spawn.spawnDelay);
        }

        Debug.Log("웨이브 종료");
    }

    private GameObject FindEnemyPrefab(string unitName)
    {
        foreach (GameObject prefab in enemyPrefabs)
        {
            if (prefab.name == unitName)
                return prefab;
        }

        return null;
    }
}
