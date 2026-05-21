using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnData : MonoBehaviour
{
    public string unitName;
    public float spawnDelay;

    public SpawnData(string u, float s)
    {
        unitName = u;
        spawnDelay = s;
    }
}
