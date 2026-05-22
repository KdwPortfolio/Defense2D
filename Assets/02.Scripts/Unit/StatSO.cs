using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Stat", menuName = "StatSO")]
public class StatSO : ScriptableObject
{  
    [SerializeField] private int health;
    public int Health { get { return health; } }

    [SerializeField] private int damage;
    public int Damage { get { return damage; } }

    [SerializeField] private float range;
    public float Range { get { return range; } }

    [SerializeField] private float attackSpeed;
    public float AttackSpeed { get { return attackSpeed; } }

    [SerializeField] private float moveSpeed;
    public float MoveSpeed { get { return moveSpeed; } }

    [SerializeField] private int knockBackCount;
    public int KnockBackCount { get { return knockBackCount; } }

    [SerializeField] private int goldDrop;
    public int GoldDrop { get { return goldDrop; } }
}
