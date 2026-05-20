using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Spawn", menuName = "SpawnSO")]
public class SpawnSO : ScriptableObject
{
    [SerializeField] private GameObject prefab;
    public GameObject Prefab { get { return prefab; } }

    [SerializeField] private int cost;
    public int Cost { get { return cost; } }

    [SerializeField] private float cooltime;
    public float Cooltime { get { return cooltime; } }

}
