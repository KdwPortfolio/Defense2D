using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Castle", menuName = "CastleSO")]
public class CastleSO : ScriptableObject
{
    [SerializeField] private int health;
    public int Health { get { return health;  } }
}

