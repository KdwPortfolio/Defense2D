using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform spawnPoint;

    private Queue<SpawnData> spawnData;

    void Start()
    {
        spawnData = TxtConvert.instance.GetSpawnQueue();

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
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

            Instantiate(prefab, spawnPoint.position, Quaternion.identity);

            Debug.Log(spawn.unitName + " 소환 / " + spawn.spawnDelay + "초 대기");

            yield return new WaitForSeconds(spawn.spawnDelay);
        }

        Debug.Log("적 스폰 종료");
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
