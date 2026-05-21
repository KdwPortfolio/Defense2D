using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    public GameObject[] enemyPrefabs;

    Queue<SpawnData> spawnData;

    void Start()
    {
        spawnData = new Queue<SpawnData>();

        while (spawnData.Count > 0)
        {
            SpawnData spawn = spawnData.Dequeue();

            for (int i = 0; i < enemyPrefabs.Length; i++)
            {
                if (spawn.unitName == enemyPrefabs[i].name)
                {
                    Instantiate(enemyPrefabs[i]);
                    StartCoroutine(Delay(spawn.spawnDelay));
                }
            }
        }
    }

    IEnumerator Delay(float time)
    {
        yield return new WaitForSeconds(time);
    }
}
